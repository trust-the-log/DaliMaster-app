namespace DaliMaster.Core.Services;

public sealed class BackupDevice
{
    public int ShortAddr { get; set; }
    public string Name { get; set; } = "";
    public int DeviceType { get; set; } = -1;
    public bool[] Groups { get; set; } = new bool[16];
    public int[] Scenes { get; set; } = Enumerable.Repeat(-1, 16).ToArray();
}

public sealed class BackupProject
{
    public string Name { get; set; } = "Progetto";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public List<BackupDevice> Devices { get; set; } = new();
}
