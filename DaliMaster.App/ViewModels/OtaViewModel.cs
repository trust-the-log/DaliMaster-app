using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Services;
using Microsoft.Win32;

namespace DaliMaster.App.ViewModels;

public partial class OtaViewModel : ObservableObject
{
    private readonly AppSession _s;
    private readonly HttpOtaService _http = new();

    public OtaViewModel(AppSession s)
    {
        _s = s;
        _host = s.Settings.Host;   
    }

    [ObservableProperty] private string _filePath = "";
    [ObservableProperty] private string _host;
    [ObservableProperty] private double _progress;
    [ObservableProperty] private string _progressText = "";
    [ObservableProperty] private string _statusText = "";
    [ObservableProperty] private bool _busy;

    [RelayCommand]
    private void Browse()
    {
        var dlg = new OpenFileDialog { Filter = Loc.I["ota_dlg_filter"] };
        if (dlg.ShowDialog() == true) FilePath = dlg.FileName;
    }

    [RelayCommand]
    private async Task StartProtocolAsync()
    {
        if (_s.Ota is null) { StatusText = Loc.I["st_notconn"]; return; }
        if (!Valid()) return;
        Busy = true; StatusText = Loc.I["ota_updating_proto"];
        try
        {
            await _s.Ota.UpdateAsync(FilePath, Prog());
            StatusText = Loc.I["ota_done"];
        }
        catch (Exception ex) { StatusText = Loc.I["common_error"] + ex.Message; }
        finally { Busy = false; }
    }

    [RelayCommand]
    private async Task StartHttpAsync()
    {
        if (!Valid()) return;
        if (string.IsNullOrWhiteSpace(Host)) { StatusText = Loc.I["ota_needip"]; return; }
        Busy = true; StatusText = Loc.I.F("ota_updating_http_fmt", Host);
        try
        {
            await _http.UpdateAsync(Host, FilePath, Prog());
            StatusText = Loc.I["ota_done"];
        }
        catch (Exception ex) { StatusText = Loc.I["common_error"] + ex.Message; }
        finally { Busy = false; }
    }

    private bool Valid()
    {
        if (File.Exists(FilePath)) return true;
        StatusText = Loc.I["ota_pickfile"];
        return false;
    }

    private IProgress<double> Prog() => new Progress<double>(p => Dispatch(() =>
    {
        Progress = p; ProgressText = p.ToString("P0");
    }));

    private static void Dispatch(Action a) => System.Windows.Application.Current?.Dispatcher.Invoke(a);
}
