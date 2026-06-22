using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Services;
using Microsoft.Win32;

namespace DaliMaster.App.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly AppSession _s;
    private readonly DevicesViewModel _devices;
    private readonly BackupService _backup;
    private readonly ThemeService _theme;
    private readonly AppSettings _settings;

    public SettingsViewModel(AppSession s, DevicesViewModel devices, BackupService backup,
                             ThemeService theme, AppSettings settings)
    {
        _s = s; _devices = devices; _backup = backup; _theme = theme; _settings = settings;
        _themeIndex = settings.Theme switch { "light" => 1, "dark" => 2, _ => 0 };
        _languageIndex = settings.Language == "en" ? 1 : 0;
    }

    // ── Aspetto ────────────────────────────────────────────────────────────────
    [ObservableProperty] private int _themeIndex;     // 0 auto · 1 chiaro · 2 scuro
    [ObservableProperty] private int _languageIndex;  // 0 it · 1 en

    partial void OnThemeIndexChanged(int value)
    {
        var mode = value switch { 1 => AppThemeMode.Light, 2 => AppThemeMode.Dark, _ => AppThemeMode.Auto };
        _theme.Apply(mode);
        _settings.Theme = ThemeService.ToKey(mode);
        _settings.Save();
    }

    partial void OnLanguageIndexChanged(int value)
    {
        var lang = value == 1 ? "en" : "it";
        Loc.I.Set(lang);
        _settings.Language = lang;
        _settings.Save();
    }

    // ── Rete / manutenzione / backup ────────────────────────────────────────────
    [ObservableProperty] private string _ssid = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _apSsid = "DALI-Setup";
    [ObservableProperty] private string _apPassword = "dali1234";
    [ObservableProperty] private string _apIp = "192.168.4.1";
    [ObservableProperty] private string _statusText = "";

    [RelayCommand]
    private async Task ConnectStaAsync()
    {
        if (_s.Network is null) { StatusText = Loc.I["st_notconn"]; return; }
        var r = await _s.Network.ConnectStaAsync(Ssid, Password);
        StatusText = r.Ok ? Loc.I.F("set_wifi_ok_fmt", r.Ip) : Loc.I["set_wifi_ko"];
    }

    [RelayCommand]
    private async Task SetApAsync()
    {
        if (_s.Network is null) return;
        await _s.Network.SetApAsync(ApSsid, ApPassword, ApIp);
        StatusText = Loc.I["set_ap_applied"];
    }

    [RelayCommand]
    private async Task RebootAsync()
    {
        if (_s.Client is null) return;
        await _s.Client.RebootAsync();
        StatusText = Loc.I["set_reboot_done"];
    }

    [RelayCommand]
    private async Task ClearLampsAsync()
    {
        if (_s.Client is null) return;
        await _s.Client.LampClearAllAsync();
        StatusText = Loc.I["set_cleared"];
    }

    [RelayCommand]
    private async Task ExportBackupAsync()
    {
        var dlg = new SaveFileDialog { Filter = Loc.I["backup_dlg_filter"], FileName = "dali_backup.json" };
        if (dlg.ShowDialog() != true) return;
        var proj = new BackupProject { Name = "DaliMaster" };
        foreach (var d in _devices.Devices)
        {
            var bd = new BackupDevice { ShortAddr = d.ShortAddress, Name = d.Name, DeviceType = d.DeviceType };
            Array.Copy(d.Groups, bd.Groups, 16);
            Array.Copy(d.SceneLevels, bd.Scenes, 16);
            proj.Devices.Add(bd);
        }
        await _backup.ExportJsonAsync(proj, dlg.FileName);
        _backup.SaveToDb(proj);
        StatusText = Loc.I.F("set_backup_done_fmt", proj.Devices.Count);
    }

    [RelayCommand]
    private async Task ImportBackupAsync()
    {
        var dlg = new OpenFileDialog { Filter = Loc.I["backup_dlg_filter"] };
        if (dlg.ShowDialog() != true) return;
        var proj = await _backup.ImportJsonAsync(dlg.FileName);
        foreach (var bd in proj.Devices)
        {
            var d = _devices.Devices.FirstOrDefault(x => x.ShortAddress == bd.ShortAddr);
            if (d != null) { d.Name = bd.Name; Array.Copy(bd.Groups, d.Groups, 16); Array.Copy(bd.Scenes, d.SceneLevels, 16); }
        }
        StatusText = Loc.I.F("set_import_done_fmt", proj.Devices.Count);
    }
}
