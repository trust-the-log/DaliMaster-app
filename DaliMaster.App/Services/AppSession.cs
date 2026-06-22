using CommunityToolkit.Mvvm.ComponentModel;
using DaliMaster.Core;
using DaliMaster.Core.Abstractions;
using DaliMaster.Core.Messages;
using DaliMaster.Core.Services;

namespace DaliMaster.App.Services;

public partial class AppSession : ObservableObject
{
    private readonly ILinkFactory _factory;
    private IDaliLink? _link;

    public AppSession(ILinkFactory factory) { _factory = factory; Status = Loc.I["st_disconnected"]; }

    public ConnectionSettings Settings { get; } = new();

    public DaliLinkClient?   Client     { get; private set; }
    public ParameterService? Parameters { get; private set; }
    public GroupService?     Groups     { get; private set; }
    public SceneService?     Scenes     { get; private set; }
    public CommissionService? Commission { get; private set; }
    public NetworkService?   Network    { get; private set; }
    public OtaService?       Ota        { get; private set; }

    [ObservableProperty] private bool _isConnected;
    [ObservableProperty] private string _status = "";

    public event EventHandler<ScanHit>? ScanHit;
    public event EventHandler<int>? ScanDone;
    public event EventHandler<CommStatusDto>? CommEvent;
    public event EventHandler<MonitorFrameDto>? MonitorFrame;
    public event EventHandler<Heartbeat>? Heartbeat;
    public event EventHandler<LogEvent>? LogReceived;
    public event EventHandler<bool>? ConnectionChanged;

    public async Task ConnectAsync(CancellationToken ct = default)
    {
        await DisconnectAsync();
        _link  = _factory.Create(Settings);
        Client = new DaliLinkClient(_link);

        Client.ScanHit      += (_, e) => ScanHit?.Invoke(this, e);
        Client.ScanDone     += (_, e) => ScanDone?.Invoke(this, e);
        Client.CommEvent    += (_, e) => CommEvent?.Invoke(this, e);
        Client.MonitorFrame += (_, e) => MonitorFrame?.Invoke(this, e);
        Client.Heartbeat    += (_, e) => Heartbeat?.Invoke(this, e);
        Client.LogReceived  += (_, e) => LogReceived?.Invoke(this, e);
        Client.ConnectionChanged += OnConnChanged;

        await Client.ConnectAsync(ct);

        Parameters = new ParameterService(Client);
        Groups     = new GroupService(Client);
        Scenes     = new SceneService(Client);
        Commission = new CommissionService(Client);
        Network    = new NetworkService(Client);
        Ota        = new OtaService(Client);

        IsConnected = true;
        Status = $"{Loc.I["st_connected"]} · {Settings}";
        ConnectionChanged?.Invoke(this, true);
    }

    private void OnConnChanged(object? sender, bool connected)
    {
        if (!connected)
        {
            IsConnected = false;
            Status = Loc.I["st_disconnected"];
            ConnectionChanged?.Invoke(this, false);
        }
    }

    public async Task DisconnectAsync()
    {
        if (Client != null)
        {
            try { await Client.DisconnectAsync(); await Client.DisposeAsync(); } catch { }
            Client = null;
        }
        _link = null;
        Parameters = null; Groups = null; Scenes = null; Commission = null; Network = null; Ota = null;
        IsConnected = false;
        Status = Loc.I["st_disconnected"];
    }
}
