using DaliMaster.Core.Dali;

namespace DaliMaster.Core.Services;

public sealed class GroupService
{
    private readonly DaliLinkClient _c;
    public GroupService(DaliLinkClient c) => _c = c;

    /// <summary>Legge i 16 bit di appartenenza ai gruppi.</summary>
    public async Task<bool[]> ReadMembershipAsync(int addr, CancellationToken ct = default)
    {
        var lo = await _c.SendDaliAsync(DaliCommands.QueryGroups0_7(addr), ct);
        var hi = await _c.SendDaliAsync(DaliCommands.QueryGroups8_15(addr), ct);
        var m = new bool[16];
        byte l = lo.HasAnswer ? lo.Answer : (byte)0;
        byte h = hi.HasAnswer ? hi.Answer : (byte)0;
        for (int i = 0; i < 8; i++) { m[i] = (l & (1 << i)) != 0; m[i + 8] = (h & (1 << i)) != 0; }
        return m;
    }

    public Task AddAsync(int addr, int group, CancellationToken ct = default)
        => _c.SendDaliAsync(DaliCommands.AddToGroup(addr, group), ct);
    public Task RemoveAsync(int addr, int group, CancellationToken ct = default)
        => _c.SendDaliAsync(DaliCommands.RemoveFromGroup(addr, group), ct);

    public Task SetAsync(int addr, int group, bool member, CancellationToken ct = default)
        => member ? AddAsync(addr, group, ct) : RemoveAsync(addr, group, ct);
}
