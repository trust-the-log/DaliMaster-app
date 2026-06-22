using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;

namespace DaliMaster.App.ViewModels;

public partial class LogViewModel : ObservableObject
{
    private const int MaxLines = 500;
    public LogViewModel(AppSession s)
    {
        s.LogReceived += (_, e) => Add($"[dev] {e.Message}");
        s.ConnectionChanged += (_, c) => Add(c ? Loc.I["log_connected"] : Loc.I["log_disconnected"]);
        s.ScanDone += (_, n) => Add(Loc.I.F("log_scan_fmt", n));
    }

    public ObservableCollection<string> Lines { get; } = new();

    private void Add(string m) => System.Windows.Application.Current?.Dispatcher.Invoke(() =>
    {
        Lines.Insert(0, $"{DateTime.Now:HH:mm:ss}  {m}");
        while (Lines.Count > MaxLines) Lines.RemoveAt(Lines.Count - 1);
    });

    [RelayCommand] private void Clear() => Lines.Clear();
}
