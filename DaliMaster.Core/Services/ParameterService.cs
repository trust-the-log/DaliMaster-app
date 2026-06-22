using DaliMaster.Core.Dali;
using DaliMaster.Core.Domain;

namespace DaliMaster.Core.Services;

public sealed class ParameterService
{
    private readonly DaliLinkClient _c;
    public ParameterService(DaliLinkClient c) => _c = c;

    public async Task<DeviceParameters> ReadAllAsync(int addr, CancellationToken ct = default)
    {
        var p = new DeviceParameters();
        p.Status       = (await _c.SendDaliAsync(DaliCommands.QueryStatus(addr), ct)).Answer;
        p.ActualLevel  = Val(await _c.SendDaliAsync(DaliCommands.QueryActualLevel(addr), ct));
        p.MaxLevel     = Val(await _c.SendDaliAsync(DaliCommands.QueryMaxLevel(addr), ct));
        p.MinLevel     = Val(await _c.SendDaliAsync(DaliCommands.QueryMinLevel(addr), ct));
        p.PowerOnLevel = Val(await _c.SendDaliAsync(DaliCommands.QueryPowerOnLevel(addr), ct));
        p.FailureLevel = Val(await _c.SendDaliAsync(DaliCommands.QueryFailureLevel(addr), ct));
        p.DeviceType   = Val(await _c.SendDaliAsync(DaliCommands.QueryDeviceType(addr), ct));
        return p;
    }

    public async Task SetMaxAsync(int addr, int v, CancellationToken ct = default)     { foreach (var f in DaliCommands.SetMaxLevel(addr, v)) await _c.SendDaliAsync(f, ct); }
    public async Task SetMinAsync(int addr, int v, CancellationToken ct = default)     { foreach (var f in DaliCommands.SetMinLevel(addr, v)) await _c.SendDaliAsync(f, ct); }
    public async Task SetPowerOnAsync(int addr, int v, CancellationToken ct = default) { foreach (var f in DaliCommands.SetPowerOnLevel(addr, v)) await _c.SendDaliAsync(f, ct); }
    public async Task SetFailureAsync(int addr, int v, CancellationToken ct = default) { foreach (var f in DaliCommands.SetFailureLevel(addr, v)) await _c.SendDaliAsync(f, ct); }

    private static int Val(Messages.DaliReply r) => r.HasAnswer ? r.Answer : -1;
}
