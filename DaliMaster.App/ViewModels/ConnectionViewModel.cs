using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Abstractions;

namespace DaliMaster.App.ViewModels;

public partial class ConnectionViewModel : ObservableObject
{
    private readonly AppSession _session;
    private readonly ILinkFactory _factory;

    public ConnectionViewModel(AppSession session, ILinkFactory factory)
    {
        _session = session;
        _factory = factory;
        _session.ConnectionChanged += (_, c) => Dispatch(() => Connected = c);
        _session.Heartbeat += (_, hb) => Dispatch(() =>
            StatusText = Loc.I.F("conn_hb_fmt", hb.UptimeMs / 1000, hb.FreeHeap / 1024));
        RefreshPorts();
        StatusText = Loc.I["st_disconnected"];
    }

    public ObservableCollection<SerialPortInfo> Ports { get; } = new();

    [ObservableProperty] private int _transportIndex;         
    [ObservableProperty] private string _host = "192.168.4.1";
    [ObservableProperty] private int _port = 7000;
    [ObservableProperty] private SerialPortInfo? _selectedPort;
    [ObservableProperty] private string _statusText = "";
    [ObservableProperty] private bool _connected;
    [ObservableProperty] private bool _busy;

    partial void OnTransportIndexChanged(int value)
    {
        OnPropertyChanged(nameof(WifiVisible));
        OnPropertyChanged(nameof(UsbVisible));
    }
    partial void OnConnectedChanged(bool value)
    {
        OnPropertyChanged(nameof(ConnectVisible));
        OnPropertyChanged(nameof(DisconnectVisible));
        if (!value) StatusText = Loc.I["st_disconnected"];
    }

    public Visibility WifiVisible       => TransportIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
    public Visibility UsbVisible        => TransportIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ConnectVisible    => Connected ? Visibility.Collapsed : Visibility.Visible;
    public Visibility DisconnectVisible => Connected ? Visibility.Visible : Visibility.Collapsed;

    [RelayCommand]
    private void RefreshPorts()
    {
        var current = SelectedPort?.Port;
        Ports.Clear();
        foreach (var p in _factory.ListSerialPortsDetailed()) Ports.Add(p);
        SelectedPort = Ports.FirstOrDefault(x => x.Port == current) ?? Ports.FirstOrDefault();
    }

    [RelayCommand]
    private async Task ConnectAsync()
    {
        if (Busy) return;
        Busy = true;
        StatusText = Loc.I["st_connecting"];
        try
        {
            _session.Settings.Kind = TransportIndex == 0 ? LinkKind.Tcp : LinkKind.Serial;
            _session.Settings.Host = Host;
            _session.Settings.Port = Port;
            _session.Settings.PortName = SelectedPort?.Port ?? "";
            await _session.ConnectAsync();

            var info = await _session.Client!.GetInfoAsync();
            StatusText = Loc.I.F("conn_connected_fmt", info.Name, info.FwMajor, info.FwMinor, info.IdfVersion);
        }
        catch (Exception ex)
        {
            StatusText = Loc.I["common_error"] + ex.Message;
            await _session.DisconnectAsync();
        }
        finally { Busy = false; }
    }

    [RelayCommand]
    private async Task DisconnectAsync() => await _session.DisconnectAsync();

    private static void Dispatch(Action a)
        => System.Windows.Application.Current?.Dispatcher.Invoke(a);
}
