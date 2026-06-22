using DaliMaster.Core.Messages;

namespace DaliMaster.Core.Services;

public sealed class NetworkService
{
    private readonly DaliLinkClient _c;
    public NetworkService(DaliLinkClient c) => _c = c;

    public Task<NetInfo> GetAsync(CancellationToken ct = default) => _c.NetGetAsync(ct);
    public Task<NetStaResult> ConnectStaAsync(string ssid, string pass, CancellationToken ct = default) => _c.NetSetStaAsync(ssid, pass, ct);
    public Task SetApAsync(string ssid, string pass, string ip, CancellationToken ct = default) => _c.NetSetApAsync(ssid, pass, ip, ct);
}
