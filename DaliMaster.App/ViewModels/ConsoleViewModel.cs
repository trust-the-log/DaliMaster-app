using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Dali;

namespace DaliMaster.App.ViewModels;

public partial class ConsoleViewModel : ObservableObject
{
    private readonly AppSession _s;
    public ConsoleViewModel(AppSession s) => _s = s;

    public ObservableCollection<string> Lines { get; } = new();

    [ObservableProperty] private string _byte1Hex = "FE";
    [ObservableProperty] private string _byte2Hex = "00";
    [ObservableProperty] private bool _twice;
    [ObservableProperty] private bool _expectAnswer;
    [ObservableProperty] private string _statusText = "";

    [RelayCommand]
    private async Task SendAsync()
    {
        if (_s.Client is null) { StatusText = Loc.I["st_notconn"]; return; }
        if (!TryHex(Byte1Hex, out var b1) || !TryHex(Byte2Hex, out var b2))
        { StatusText = Loc.I["con_badhex"]; return; }

        var frame = new DaliFrame(b1, b2) { Twice = Twice, ExpectAnswer = ExpectAnswer };
        var reply = await _s.Client.SendDaliAsync(frame);
        string rx = reply.HasAnswer ? $"RX 0x{reply.Answer:X2}" : Loc.I["con_noanswer"];
        Add($"TX {b1:X2} {b2:X2}{(Twice ? " x2" : "")}  →  {rx}");
    }

    [RelayCommand] private Task BroadcastOffAsync() => Quick(DaliCommands.BroadcastOff(), Loc.I["con_bcoff"]);
    [RelayCommand] private Task BroadcastMaxAsync() => Quick(DaliFrame.Cmd16(DaliAddress.BroadcastCommand, DaliOpcode.RecallMax), Loc.I["con_bcmax"]);
    [RelayCommand] private void Clear() => Lines.Clear();

    private async Task Quick(DaliFrame f, string label)
    {
        if (_s.Client is null) { StatusText = Loc.I["st_notconn"]; return; }
        await _s.Client.SendDaliAsync(f);
        Add(label);
    }

    private void Add(string s) => Lines.Insert(0, $"{DateTime.Now:HH:mm:ss}  {s}");

    private static bool TryHex(string s, out byte b)
        => byte.TryParse(s.Replace("0x", "").Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b);
}
