using DaliMaster.Core.Dali;

namespace DaliMaster.Core.Services;

public sealed class SceneService
{
    private readonly DaliLinkClient _c;
    public SceneService(DaliLinkClient c) => _c = c;

    public async Task StoreAsync(int addr, int scene, int level, CancellationToken ct = default)
    {
        await _c.SendDaliAsync(DaliCommands.SetDtr0(level), ct);
        await _c.SendDaliAsync(DaliCommands.StoreScene(addr, scene), ct);
    }
    public Task RemoveAsync(int addr, int scene, CancellationToken ct = default)
        => _c.SendDaliAsync(DaliCommands.RemoveScene(addr, scene), ct);
    public Task RecallAsync(int addr, int scene, CancellationToken ct = default)
        => _c.SendDaliAsync(DaliCommands.GotoScene(addr, scene), ct);
    public async Task<int> QueryLevelAsync(int addr, int scene, CancellationToken ct = default)
    {
        var r = await _c.SendDaliAsync(DaliCommands.QuerySceneLevel(addr, scene), ct);
        return r.HasAnswer ? r.Answer : -1;
    }
}
