using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Messages;

namespace DaliMaster.App.ViewModels;

public sealed record MonitorRow(string Time, string Dir, string Hex);

public partial class MonitorViewModel : ObservableObject
{
    private const int MaxRows = 1000;
    private readonly AppSession _s;

    public MonitorViewModel(AppSession s)
    {
        _s = s;
        _s.MonitorFrame += (_, f) => Dispatch(() => OnFrame(f));
    }

    public ObservableCollection<MonitorRow> Rows { get; } = new();

    [ObservableProperty] private bool _running;
    [ObservableProperty] private string _statusText = "";

    private void OnFrame(MonitorFrameDto f)
    {
        string hex = string.Join(" ", f.Data.Select(b => b.ToString("X2")));
        string dir = f.Direction == MonitorDirection.Forward ? "→ TX" : "← RX";
        Rows.Insert(0, new MonitorRow($"{f.TimestampUs / 1000.0:F1} ms", dir, hex));
        while (Rows.Count > MaxRows) Rows.RemoveAt(Rows.Count - 1);
    }

    [RelayCommand]
    private async Task StartAsync()
    {
        if (_s.Client is null) { StatusText = Loc.I["st_notconn"]; return; }
        await _s.Client.MonitorStartAsync();
        Running = true; StatusText = Loc.I["mon_active"];
    }

    [RelayCommand]
    private async Task StopAsync()
    {
        if (_s.Client is null) return;
        await _s.Client.MonitorStopAsync();
        Running = false; StatusText = Loc.I["mon_stopped"];
    }

    [RelayCommand] private void Clear() => Rows.Clear();

    private static void Dispatch(Action a) => System.Windows.Application.Current?.Dispatcher.Invoke(a);
}
