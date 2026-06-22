namespace DaliMaster.Core.Abstractions;

public enum LinkKind { Serial, Tcp }

public sealed class ConnectionSettings
{
    public LinkKind Kind { get; set; } = LinkKind.Tcp;

  
    public string PortName { get; set; } = "COM3";
    public int    BaudRate { get; set; } = 921600;

 
    public string Host { get; set; } = "192.168.4.1";
    public int    Port { get; set; } = 7000;

    public override string ToString() =>
        Kind == LinkKind.Serial ? $"USB {PortName}" : $"WiFi {Host}:{Port}";
}
