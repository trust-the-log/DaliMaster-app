using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Dali;
using DaliMaster.Core.Domain;
using DaliMaster.Core.Messages;

namespace DaliMaster.App.ViewModels;

public partial class DevicesViewModel : ObservableObject
{
    private readonly AppSession _s;

    public DevicesViewModel(AppSession s)
    {
        _s = s;
        _s.ScanHit  += (_, h) => Dispatch(() => OnScanHit(h));
        _s.ScanDone += (_, n) => Dispatch(() => { Scanning = false; StatusText = Loc.I.F("dev_scandone_fmt", n); });
    }

    public ObservableCollection<DaliDevice> Devices { get; } = new();

    [ObservableProperty] private DaliDevice? _selectedDevice;
    [ObservableProperty] private int _selectedLevel;
    [ObservableProperty] private string _editName = "";
    [ObservableProperty] private DeviceParameters? _params;
    [ObservableProperty] private bool _scanning;
    [ObservableProperty] private string _statusText = "";

    partial void OnSelectedDeviceChanged(DaliDevice? value)
    {
        if (value != null) { EditName = value.Name; SelectedLevel = value.Level; }
        Params = null;
    }

    private void OnScanHit(ScanHit h)
    {
        var d = Find(h.Address) ?? AddDevice(h.Address);
        d.Online = true;
        d.StatusByte = h.Status;
        if (h.Level != 0xFF) d.Level = h.Level;
    }

    private DaliDevice? Find(int addr) => Devices.FirstOrDefault(x => x.ShortAddress == addr);
    private DaliDevice AddDevice(int addr)
    {
        var d = new DaliDevice(addr) { Name = Loc.I.F("default_lampname", addr) };
        int i = 0; while (i < Devices.Count && Devices[i].ShortAddress < addr) i++;
        Devices.Insert(i, d);
        return d;
    }

    [RelayCommand]
    private async Task ScanAsync()
    {
        if (_s.Client is null) { StatusText = Loc.I["st_notconn"]; return; }
        foreach (var d in Devices) d.Online = false;
        Scanning = true; StatusText = Loc.I["dev_scanning"];
        await _s.Client.ScanStartAsync(0, 63);
    }

    [RelayCommand]
    private async Task RefreshNamesAsync()
    {
        if (_s.Client is null) return;
        var lamps = await _s.Client.LampListAsync();
        foreach (var l in lamps)
        {
            var d = Find(l.Address) ?? AddDevice(l.Address);
            d.Name = l.Name; d.Level = l.Level;
        }
        StatusText = Loc.I.F("dev_names_fmt", lamps.Count);
    }

    [RelayCommand] private Task OnAsync()  => Send(DaliCommands.On(Sel));
    [RelayCommand] private Task OffAsync() => Send(DaliCommands.Off(Sel));
    [RelayCommand] private Task SetLevelAsync()
    {
        if (SelectedDevice != null) SelectedDevice.Level = SelectedLevel;
        return Send(DaliCommands.SetLevel(Sel, SelectedLevel));
    }

    [RelayCommand]
    private async Task IdentifyAsync()
    {
        if (_s.Client is null || SelectedDevice is null) return;
        for (int i = 0; i < 3; i++)
        {
            await _s.Client.SendDaliAsync(DaliCommands.On(Sel));
            await Task.Delay(250);
            await _s.Client.SendDaliAsync(DaliCommands.Off(Sel));
            await Task.Delay(250);
        }
    }

    [RelayCommand]
    private async Task ReadParamsAsync()
    {
        if (_s.Parameters is null || SelectedDevice is null) return;
        Params = await _s.Parameters.ReadAllAsync(Sel);
        SelectedDevice.DeviceType = Params.DeviceType;
        StatusText = Loc.I["dev_params_read"];
    }

    [RelayCommand]
    private async Task SaveNameAsync()
    {
        if (_s.Client is null || SelectedDevice is null) return;
        SelectedDevice.Name = EditName;
        await _s.Client.LampSaveAsync(new LampInfo((byte)Sel, (byte)SelectedDevice.Level, EditName));
        StatusText = Loc.I["dev_name_saved"];
    }

    private int Sel => SelectedDevice?.ShortAddress ?? 0;
    private Task Send(DaliFrame f) => _s.Client is null ? Task.CompletedTask : _s.Client.SendDaliAsync(f);
    private static void Dispatch(Action a) => System.Windows.Application.Current?.Dispatcher.Invoke(a);
}
