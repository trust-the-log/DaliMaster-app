using System.Collections.Concurrent;
using DaliMaster.Core.Abstractions;
using DaliMaster.Core.Dali;
using DaliMaster.Core.Messages;
using DaliMaster.Protocol;

namespace DaliMaster.Core;

/// <summary>
/// Facade applicativa sopra un <see cref="IDaliLink"/>: correla richieste/risposte
/// via SEQ e demultiplexa gli eventi asincroni in eventi .NET tipizzati.
/// </summary>
public sealed class DaliLinkClient : IAsyncDisposable
{
    private readonly IDaliLink _link;
    private readonly FrameStreamReader _reader = new();
    private readonly ConcurrentDictionary<ushort, TaskCompletionSource<Frame>> _pending = new();
    private int _seq;

    public DaliLinkClient(IDaliLink link)
    {
        _link = link;
        _link.BytesReceived += OnBytes;
        _link.ConnectionChanged += (_, c) => ConnectionChanged?.Invoke(this, c);
    }

    public bool IsConnected => _link.IsConnected;
    public string Description => _link.Description;

    // ── Eventi asincroni ───────────────────────────────────────────────────────
    public event EventHandler<bool>? ConnectionChanged;
    public event EventHandler<ScanHit>? ScanHit;
    public event EventHandler<int>? ScanDone;
    public event EventHandler<CommStatusDto>? CommEvent;
    public event EventHandler<MonitorFrameDto>? MonitorFrame;
    public event EventHandler<Heartbeat>? Heartbeat;
    public event EventHandler<LogEvent>? LogReceived;

    public Task ConnectAsync(CancellationToken ct = default) => _link.ConnectAsync(ct);
    public Task DisconnectAsync() => _link.DisconnectAsync();

    // ── Richiesta/risposta correlata ───────────────────────────────────────────
    private async Task<Frame> RequestAsync(MessageType type, byte[]? payload = null,
                                           int timeoutMs = 4000, CancellationToken ct = default)
    {
        ushort seq = (ushort)(System.Threading.Interlocked.Increment(ref _seq) & 0xFFFF);
        if (seq == 0) seq = (ushort)(System.Threading.Interlocked.Increment(ref _seq) & 0xFFFF);

        var tcs = new TaskCompletionSource<Frame>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[seq] = tcs;
        try
        {
            var frame = Frame.Request(type, seq, payload);
            await _link.SendAsync(FrameCodec.Encode(frame), ct).ConfigureAwait(false);

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(timeoutMs);
            await using (cts.Token.Register(() => tcs.TrySetCanceled()))
                return await tcs.Task.ConfigureAwait(false);
        }
        finally { _pending.TryRemove(seq, out _); }
    }

    private static void EnsureNoError(Frame f)
    {
        if (!f.IsError) return;
        var r = new PayloadReader(f.Payload);
        byte code = r.U8();
        string msg = r.Remaining > 0 ? r.Str() : "errore";
        throw new DaliLinkException(code, msg);
    }

    private void OnBytes(object? sender, ReadOnlyMemory<byte> data)
    {
        foreach (var f in _reader.Feed(data.Span))
        {
            if (f.IsEvent) { DispatchEvent(f); continue; }
            if (_pending.TryRemove(f.Seq, out var tcs)) tcs.TrySetResult(f);
        }
    }

    private void DispatchEvent(Frame f)
    {
        var r = new PayloadReader(f.Payload);
        switch (f.Type)
        {
            case MessageType.EvtScanHit:
                ScanHit?.Invoke(this, new ScanHit(r.U8(), r.U8(), r.U8())); break;
            case MessageType.EvtScanDone:
                ScanDone?.Invoke(this, r.U8()); break;
            case MessageType.EvtComm:
                CommEvent?.Invoke(this, new CommStatusDto((CommState)r.U8(), r.U8(), r.U8(), r.U32())); break;
            case MessageType.EvtMonitor:
            {
                uint ts = r.U32(); var dir = (MonitorDirection)r.U8(); byte n = r.U8();
                MonitorFrame?.Invoke(this, new MonitorFrameDto(ts, dir, r.Bytes(n))); break;
            }
            case MessageType.EvtHeartbeat:
                Heartbeat?.Invoke(this, new Heartbeat(r.U32(), r.U32(), r.U8() != 0)); break;
            case MessageType.EvtLog:
                LogReceived?.Invoke(this, new LogEvent(r.U8(), r.Str())); break;
        }
    }

    // ── Comandi tipizzati ──────────────────────────────────────────────────────
    public async Task<PingResult> PingAsync(CancellationToken ct = default)
    {
        var f = await RequestAsync(MessageType.Ping, null, 3000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload); return new PingResult(r.U32(), r.U32());
    }

    public async Task<DeviceInfo> GetInfoAsync(CancellationToken ct = default)
    {
        var f = await RequestAsync(MessageType.Info, null, 3000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload);
        return new DeviceInfo(r.U8(), r.U8(), r.U8(), r.U32(), r.U8(), r.U8(), r.Str(), r.Str());
    }

    public Task RebootAsync(CancellationToken ct = default) => RequestAsync(MessageType.Reboot, null, 2000, ct);

    public async Task<DaliReply> SendDaliAsync(DaliFrame frame, CancellationToken ct = default)
    {
        byte flags = 0;
        if (frame.ExpectAnswer) flags |= 0x01;
        if (frame.Twice)        flags |= 0x02;
        var pl = new PayloadWriter().U8(flags).U8(frame.Data.Length).Bytes(frame.Data).ToArray();
        var f = await RequestAsync(MessageType.DaliSend, pl, 4000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload); return new DaliReply(r.U8() != 0, r.U8());
    }

    public Task ScanStartAsync(int from = 0, int to = 63, CancellationToken ct = default)
        => RequestAsync(MessageType.ScanStart, new PayloadWriter().U8(from).U8(to).ToArray(), 3000, ct);
    public Task ScanAbortAsync(CancellationToken ct = default) => RequestAsync(MessageType.ScanAbort, null, 3000, ct);

    public Task CommStartAsync(CancellationToken ct = default) => RequestAsync(MessageType.CommStart, null, 3000, ct);
    public Task CommAssignAsync(int addr, string name, CancellationToken ct = default)
        => RequestAsync(MessageType.CommAssign, new PayloadWriter().U8(addr).Str(name).ToArray(), 8000, ct);
    public Task CommSkipAsync(CancellationToken ct = default) => RequestAsync(MessageType.CommSkip, null, 5000, ct);
    public Task CommFinishAsync(CancellationToken ct = default) => RequestAsync(MessageType.CommFinish, null, 3000, ct);
    public async Task<CommStatusDto> CommStatusAsync(CancellationToken ct = default)
    {
        var f = await RequestAsync(MessageType.CommStatus, null, 3000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload); return new CommStatusDto((CommState)r.U8(), r.U8(), r.U8(), r.U32());
    }

    public Task MonitorStartAsync(CancellationToken ct = default) => RequestAsync(MessageType.MonitorStart, null, 3000, ct);
    public Task MonitorStopAsync(CancellationToken ct = default)  => RequestAsync(MessageType.MonitorStop, null, 3000, ct);

    public async Task<IReadOnlyList<LampInfo>> LampListAsync(CancellationToken ct = default)
    {
        var f = await RequestAsync(MessageType.LampList, null, 3000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload); int n = r.U8(); var list = new List<LampInfo>(n);
        for (int i = 0; i < n; i++) list.Add(new LampInfo(r.U8(), r.U8(), r.Str()));
        return list;
    }
    public Task LampSaveAsync(LampInfo l, CancellationToken ct = default)
        => RequestAsync(MessageType.LampSave, new PayloadWriter().U8(l.Address).U8(l.Level).Str(l.Name).ToArray(), 3000, ct);
    public Task LampClearAllAsync(CancellationToken ct = default) => RequestAsync(MessageType.LampClearAll, null, 3000, ct);

    public async Task<NetInfo> NetGetAsync(CancellationToken ct = default)
    {
        var f = await RequestAsync(MessageType.NetGet, null, 3000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload); return new NetInfo(r.U8() != 0, r.Str(), r.Str());
    }
    public async Task<NetStaResult> NetSetStaAsync(string ssid, string pass, CancellationToken ct = default)
    {
        var pl = new PayloadWriter().Str(ssid).Str(pass).ToArray();
        var f = await RequestAsync(MessageType.NetSetSta, pl, 10000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload); return new NetStaResult(r.U8() != 0, r.Str());
    }
    public Task NetSetApAsync(string ssid, string pass, string ip, CancellationToken ct = default)
        => RequestAsync(MessageType.NetSetAp, new PayloadWriter().Str(ssid).Str(pass).Str(ip).ToArray(), 4000, ct);

    public async Task<bool> OtaBeginAsync(uint size, CancellationToken ct = default)
    {
        var f = await RequestAsync(MessageType.OtaBegin, new PayloadWriter().U32(size).ToArray(), 5000, ct); EnsureNoError(f);
        return new PayloadReader(f.Payload).U8() != 0;
    }
    public async Task<OtaProgress> OtaDataAsync(uint offset, byte[] chunk, CancellationToken ct = default)
    {
        var pl = new PayloadWriter().U32(offset).Bytes(chunk).ToArray();
        var f = await RequestAsync(MessageType.OtaData, pl, 5000, ct); EnsureNoError(f);
        var r = new PayloadReader(f.Payload); return new OtaProgress(r.U8() != 0, r.U32());
    }
    public async Task<bool> OtaEndAsync(CancellationToken ct = default)
    {
        var f = await RequestAsync(MessageType.OtaEnd, null, 8000, ct); EnsureNoError(f);
        return new PayloadReader(f.Payload).U8() != 0;
    }
    public Task OtaAbortAsync(CancellationToken ct = default) => RequestAsync(MessageType.OtaAbort, null, 3000, ct);

    public async ValueTask DisposeAsync()
    {
        _link.BytesReceived -= OnBytes;
        await _link.DisposeAsync();
    }
}

public sealed class DaliLinkException : Exception
{
    public byte Code { get; }
    public DaliLinkException(byte code, string message) : base($"[{code}] {message}") => Code = code;
}
