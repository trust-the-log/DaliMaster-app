using CommunityToolkit.Mvvm.ComponentModel;

namespace DaliMaster.Core.Domain;

public partial class DaliDevice : ObservableObject
{
    public DaliDevice(int shortAddress) { ShortAddress = shortAddress; }

    public int ShortAddress { get; }

    [ObservableProperty] private string _name = "";
    [ObservableProperty] private bool _online;
    [ObservableProperty] private int _level;          // 0-254
    [ObservableProperty] private byte _statusByte;
    [ObservableProperty] private int _deviceType = -1;
    [ObservableProperty] private bool _selected;

    // 16 gruppi + 16 livelli di scena (NaN/-1 = sconosciuto)
    public bool[] Groups { get; } = new bool[16];
    public int[]  SceneLevels { get; } = Enumerable.Repeat(-1, 16).ToArray();

    public bool LampFailure   => (StatusByte & 0x02) != 0;
    public bool LampOn         => (StatusByte & 0x04) != 0;
    public bool MissingShort   => (StatusByte & 0x40) != 0;

    public string Display => $"A{ShortAddress:D2}  {Name}";
}
