using System.Net.Sockets;
using DaliMaster.Core.Abstractions;

namespace DaliMaster.Transport;

public sealed class TcpLink : IDaliLink
{
    private readonly string _host;
    private readonly int _port;
    private TcpClient? _client;
    private NetworkStream? _stream;
    private CancellationTokenSource? _cts;

    public TcpLink(string host, int port) { _host = host; _port = port; }

    public string Description => $"WiFi {_host}:{_port}";
    public bool IsConnected => _client?.Connected ?? false;

    public event EventHandler<bool>? ConnectionChanged;
    public event EventHandler<ReadOnlyMemory<byte>>? BytesReceived;

    public async Task ConnectAsync(CancellationToken ct = default)
    {
        _client = new TcpClient { NoDelay = true };
        await _client.ConnectAsync(_host, _port, ct);
        _stream = _client.GetStream();
        _cts = new CancellationTokenSource();
        _ = Task.Run(() => ReadLoop(_cts.Token));
        ConnectionChanged?.Invoke(this, true);
    }

    private async Task ReadLoop(CancellationToken ct)
    {
        var buf = new byte[1024];
        try
        {
            while (!ct.IsCancellationRequested && _stream != null)
            {
                int n = await _stream.ReadAsync(buf, 0, buf.Length, ct);
                if (n <= 0) break;
                BytesReceived?.Invoke(this, new ReadOnlyMemory<byte>(buf, 0, n));
            }
        }
        catch { /* disconnect */ }
        finally { ConnectionChanged?.Invoke(this, false); }
    }

    public async Task SendAsync(ReadOnlyMemory<byte> data, CancellationToken ct = default)
    {
        var s = _stream ?? throw new InvalidOperationException("non connesso");
        await s.WriteAsync(data, ct);
    }

    public Task DisconnectAsync()
    {
        _cts?.Cancel();
        _stream?.Dispose(); _stream = null;
        _client?.Close(); _client = null;
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync() { await DisconnectAsync(); }
}
