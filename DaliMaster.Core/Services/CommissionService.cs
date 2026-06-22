using DaliMaster.Core.Dali;
using DaliMaster.Core.Messages;

namespace DaliMaster.Core.Services;

public sealed class CommissionService
{
    private readonly DaliLinkClient _c;
    public CommissionService(DaliLinkClient c)
    {
        _c = c;
        _c.CommEvent += (_, s) => Progress?.Invoke(this, s);
    }

    public event EventHandler<CommStatusDto>? Progress;

    // ── Wizard commissioning (binary search lato firmware) ──────────────────────
    public Task StartAsync(CancellationToken ct = default) => _c.CommStartAsync(ct);
    public Task AssignAsync(int addr, string name, CancellationToken ct = default) => _c.CommAssignAsync(addr, name, ct);
    public Task SkipAsync(CancellationToken ct = default) => _c.CommSkipAsync(ct);
    public Task FinishAsync(CancellationToken ct = default) => _c.CommFinishAsync(ct);
    public Task<CommStatusDto> StatusAsync(CancellationToken ct = default) => _c.CommStatusAsync(ct);

    // ── Discovery: presenza su un indirizzo breve ───────────────────────────────
    public async Task<bool> IsPresentAsync(int addr, CancellationToken ct = default)
    {
        var r = await _c.SendDaliAsync(DaliCommands.QueryStatus(addr), ct);
        if (r.HasAnswer) return true;
        // fallback: QUERY CONTROL GEAR PRESENT
        var r2 = await _c.SendDaliAsync(DaliCommands.QueryControlGearPresent(addr), ct);
        return r2.HasAnswer;
    }

    /// <summary>Scansione completa 0–63 lato PC (alternativa a ScanStart del firmware).</summary>
    public async Task<IReadOnlyList<int>> DiscoverAsync(IProgress<int>? progress = null, CancellationToken ct = default)
    {
        var found = new List<int>();
        for (int a = 0; a <= 63; a++)
        {
            ct.ThrowIfCancellationRequested();
            if (await IsPresentAsync(a, ct)) found.Add(a);
            progress?.Report(a);
        }
        return found;
    }

    // ── Identificazione ─────────────────────────────────────────────────────────
    /// <summary>Legge short address, device type, versione, stato. Se full=true legge anche GTIN/firmware da memory bank 0.</summary>
    public async Task<DeviceIdentity> IdentifyAsync(int addr, bool full = false, CancellationToken ct = default)
    {
        byte status = (await _c.SendDaliAsync(DaliCommands.QueryStatus(addr), ct)).Answer;
        int type = Val(await _c.SendDaliAsync(DaliCommands.QueryDeviceType(addr), ct));
        int ver  = Val(await _c.SendDaliAsync(DaliCommands.QueryVersion(addr), ct));

        string gtin = ""; int fwMaj = -1, fwMin = -1;
        if (full)
        {
            var bank = await ReadBank0Async(addr, 0x12, ct);
            if (bank is not null)
            {
                // 62386-102: 0x03..0x08 = GTIN (6 byte); 0x09..0x0A = versione firmware (best effort).
                gtin = string.Concat(bank.Skip(3).Take(6).Select(b => b.ToString("X2")));
                if (bank.Length > 0x0A) { fwMaj = bank[0x09]; fwMin = bank[0x0A]; }
            }
        }
        bool online = status != 0xFF || type >= 0;
        return new DeviceIdentity((byte)addr, type, ver, gtin, fwMaj, fwMin, status, online);
    }

    /// <summary>Lettura grezza della memory bank 0 (null se il device non la supporta).</summary>
    public async Task<byte[]?> ReadBank0Async(int addr, int count = 0x12, CancellationToken ct = default)
    {
        await _c.SendDaliAsync(DaliCommands.SetDtr1(0), ct);   // bank 0
        await _c.SendDaliAsync(DaliCommands.SetDtr0(0), ct);   // offset 0
        var buf = new byte[count];
        for (int i = 0; i < count; i++)
        {
            var r = await _c.SendDaliAsync(DaliCommands.ReadMemoryLocation(addr), ct);
            if (!r.HasAnswer) return i == 0 ? null : buf[..i];
            buf[i] = r.Answer;
        }
        return buf;
    }

    // ── Indirizzamento manuale: re-address di un device già indirizzato ─────────
    public async Task SetShortAddressAsync(int current, int target, CancellationToken ct = default)
    {
        await _c.SendDaliAsync(DaliCommands.InitialiseFor(current), ct);  // isola il device target
        await _c.SendDaliAsync(DaliCommands.ProgramShort(target), ct);    // programma il nuovo SA
        await _c.SendDaliAsync(DaliCommands.Terminate(), ct);
    }

    /// <summary>Verifica che a 'addr' risponda un device (VERIFY SHORT ADDRESS → 0xFF).</summary>
    public async Task<bool> VerifyAsync(int addr, CancellationToken ct = default)
    {
        var r = await _c.SendDaliAsync(DaliCommands.VerifyShort(addr), ct);
        return r.HasAnswer && r.Answer == 0xFF;
    }

    private static int Val(DaliReply r) => r.HasAnswer ? r.Answer : -1;
}
