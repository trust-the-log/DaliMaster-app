using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Domain;
using DaliMaster.Core.Messages;

namespace DaliMaster.App.ViewModels;

public partial class DiscoveredItem : ObservableObject
{
    [ObservableProperty] private int _address;
    [ObservableProperty] private int _deviceType = -1;
    [ObservableProperty] private int _version = -1;
    [ObservableProperty] private string _gtin = "";
    [ObservableProperty] private string _fw = "";
    [ObservableProperty] private byte _status;

    public string AddrText    => $"A{Address:D2}";
    public string TypeText    => DeviceType < 0 ? "—" : (DeviceType == 0xFF ? "multi" : DeviceType.ToString());
    public string VersionText => Version < 0 ? "—" : Version.ToString();
    public string GtinText    => string.IsNullOrEmpty(Gtin) ? "—" : Gtin;
    public string FwText      => string.IsNullOrEmpty(Fw) ? "—" : Fw;

    partial void OnAddressChanged(int value)    => OnPropertyChanged(nameof(AddrText));
    partial void OnDeviceTypeChanged(int value) => OnPropertyChanged(nameof(TypeText));
    partial void OnVersionChanged(int value)    => OnPropertyChanged(nameof(VersionText));
    partial void OnGtinChanged(string value)    => OnPropertyChanged(nameof(GtinText));
    partial void OnFwChanged(string value)      => OnPropertyChanged(nameof(FwText));
}

public partial class CommissioningViewModel : ObservableObject
{
    private readonly AppSession _s;
    private readonly DevicesViewModel _devices;
    private readonly HashSet<int> _used = new();
    private bool _discovering;

    public CommissioningViewModel(AppSession s, DevicesViewModel devices)
    {
        _s = s; _devices = devices;
        _s.CommEvent += (_, st) => Dispatch(() => ApplyWizard(st));
        _s.ScanHit   += (_, h) => Dispatch(() => OnScanHit(h));
        _s.ScanDone  += (_, n) => Dispatch(() => OnScanDone(n));
        State = Loc.I["comm_state_idle"];
    }

    // ── Modalità ────────────────────────────────────────────────────────────────
    [ObservableProperty] private int _modeIndex;   
    public bool IsScanMode   => ModeIndex == 0;
    public bool IsNewMode    => ModeIndex == 1;
    public bool IsManualMode => ModeIndex == 2;
    partial void OnModeIndexChanged(int value)
    {
        OnPropertyChanged(nameof(IsScanMode));
        OnPropertyChanged(nameof(IsNewMode));
        OnPropertyChanged(nameof(IsManualMode));
    }

    public ObservableCollection<DiscoveredItem> Discovered { get; } = new();
    [ObservableProperty] private DiscoveredItem? _selectedDevice;
    [ObservableProperty] private string _statusText = "";

    // ── Wizard "Commissiona nuovi" ──────────────────────────────────────────────
    [ObservableProperty] private string _state = "";
    [ObservableProperty] private int _found;
    [ObservableProperty] private int _remaining;
    [ObservableProperty] private string _randomHex = "";
    [ObservableProperty] private bool _waitingUser;
    [ObservableProperty] private int _assignAddr;
    [ObservableProperty] private string _assignName = "";
    [ObservableProperty] private int _suggestedFree;

    // ── "Assegnazione manuale" ──────────────────────────────────────────────────
    [ObservableProperty] private int _targetAddress;

    // ═══════════════════════════ SCAN ESISTENTI ═══════════════════════════════════
    [RelayCommand]
    private async Task ScanExistingAsync()
    {
        if (_s.Client is null) { StatusText = Loc.I["st_notconn"]; return; }
        Discovered.Clear(); _used.Clear();
        _discovering = true;
        StatusText = Loc.I["comm_discovering"];
        await _s.Client.ScanStartAsync(0, 63);
    }

    private void OnScanHit(ScanHit h)
    {
        if (!_discovering) return;
        var it = Discovered.FirstOrDefault(x => x.Address == h.Address);
        if (it is null) { it = new DiscoveredItem { Address = h.Address }; Discovered.Add(it); }
        it.Status = h.Status;
        _used.Add(h.Address);
        EnsureDevice(h.Address);
    }

    private async void OnScanDone(int n)
    {
        if (!_discovering) return;
        _discovering = false;
        SuggestedFree = NextFree();
        TargetAddress = SuggestedFree;
        StatusText = Loc.I.F("comm_found_fmt", Discovered.Count);

        if (_s.Commission is null) return;
        StatusText = Loc.I["comm_identifying"];
        foreach (var it in Discovered.ToList())
        {
            var id = await _s.Commission.IdentifyAsync(it.Address, full: false);
            it.DeviceType = id.DeviceType; it.Version = id.Version; it.Status = id.Status;
            var d = EnsureDevice(it.Address); d.DeviceType = id.DeviceType; d.Online = true;
        }
        StatusText = Loc.I.F("comm_found_fmt", Discovered.Count);
    }

    [RelayCommand]
    private async Task IdentifyFullAsync()
    {
        if (_s.Commission is null || SelectedDevice is null) return;
        StatusText = Loc.I["comm_identifying"];
        var id = await _s.Commission.IdentifyAsync(SelectedDevice.Address, full: true);
        SelectedDevice.DeviceType = id.DeviceType;
        SelectedDevice.Version = id.Version;
        SelectedDevice.Gtin = id.Gtin;
        SelectedDevice.Fw = id.FwMajor >= 0 ? $"{id.FwMajor}.{id.FwMinor}" : "";
        StatusText = Loc.I["comm_details_read"];
    }

    // ═══════════════════════════ COMMISSIONA NUOVI ════════════════════════════════
    [RelayCommand]
    private async Task StartAsync()
    {
        if (_s.Commission is null) { StatusText = Loc.I["st_notconn"]; return; }
        StatusText = Loc.I["comm_starting"];
        await _s.Commission.StartAsync();
    }

    [RelayCommand]
    private async Task AssignAsync()
    {
        if (_s.Commission is null) return;
        if (AssignAddr is < 0 or > 63) { StatusText = Loc.I["comm_addr_invalid"]; return; }
        if (_used.Contains(AssignAddr)) { StatusText = Loc.I["comm_conflict"]; return; }
        await _s.Commission.AssignAsync(AssignAddr, AssignName);
        _used.Add(AssignAddr);
        EnsureDevice(AssignAddr).Name = AssignName;
        SuggestedFree = NextFree();
        AssignAddr = SuggestedFree;            
    }

    [RelayCommand] private Task SkipAsync()   => _s.Commission?.SkipAsync()   ?? Task.CompletedTask;
    [RelayCommand] private Task FinishAsync() => _s.Commission?.FinishAsync() ?? Task.CompletedTask;

    private void ApplyWizard(CommStatusDto st)
    {
        State = StateText(st.State);
        Found = st.Found; Remaining = st.Remaining;
        RandomHex = "0x" + st.Random.ToString("X6");
        WaitingUser = st.State == CommState.WaitingUser;
        if (WaitingUser)
        {
            if (AssignAddr == 0) AssignAddr = NextFree();
            AssignName = Loc.I.F("default_lampname", AssignAddr);
        }
        if (st.State == CommState.Done) StatusText = Loc.I["comm_done"];
    }

    // ═══════════════════════════ ASSEGNAZIONE MANUALE ═════════════════════════════
    [RelayCommand]
    private async Task ReassignAsync()
    {
        if (_s.Commission is null || SelectedDevice is null) { StatusText = Loc.I["st_notconn"]; return; }
        if (TargetAddress is < 0 or > 63) { StatusText = Loc.I["comm_addr_invalid"]; return; }
        if (TargetAddress != SelectedDevice.Address && _used.Contains(TargetAddress))
        { StatusText = Loc.I["comm_conflict"]; return; }

        int old = SelectedDevice.Address;
        await _s.Commission.SetShortAddressAsync(old, TargetAddress);
        _used.Remove(old); _used.Add(TargetAddress);
        SelectedDevice.Address = TargetAddress;
        StatusText = Loc.I.F("comm_reassigned_fmt", old, TargetAddress);
    }

    // ── helper ──────────────────────────────────────────────────────────────────
    private int NextFree()
    {
        for (int a = 0; a <= 63; a++) if (!_used.Contains(a)) return a;
        return 0;
    }

    private DaliDevice EnsureDevice(int addr)
    {
        var d = _devices.Devices.FirstOrDefault(x => x.ShortAddress == addr);
        if (d is null)
        {
            d = new DaliDevice(addr) { Name = Loc.I.F("default_lampname", addr), Online = true };
            int i = 0; while (i < _devices.Devices.Count && _devices.Devices[i].ShortAddress < addr) i++;
            _devices.Devices.Insert(i, d);
        }
        return d;
    }

    private static string StateText(CommState s) => s switch
    {
        CommState.Scanning    => Loc.I["comm_state_scanning"],
        CommState.WaitingUser => Loc.I["comm_state_waiting"],
        CommState.Done        => Loc.I["comm_state_done"],
        CommState.Error       => Loc.I["comm_state_error"],
        _                     => Loc.I["comm_state_idle"],
    };

    private static void Dispatch(Action a) => System.Windows.Application.Current?.Dispatcher.Invoke(a);
}
