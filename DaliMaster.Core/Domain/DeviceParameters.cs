namespace DaliMaster.Core.Domain;

public sealed class DeviceParameters
{
    public int ActualLevel { get; set; } = -1;
    public int MaxLevel { get; set; } = -1;
    public int MinLevel { get; set; } = -1;
    public int PowerOnLevel { get; set; } = -1;
    public int FailureLevel { get; set; } = -1;
    public int DeviceType { get; set; } = -1;
    public byte Status { get; set; }
}
