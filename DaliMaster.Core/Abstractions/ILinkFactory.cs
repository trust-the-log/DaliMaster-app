namespace DaliMaster.Core.Abstractions;

public sealed record SerialPortInfo(string Port, string Description)
{
    public string Display => string.IsNullOrWhiteSpace(Description) ? Port : $"{Port} — {Description}";
}

public interface ILinkFactory
{
    IDaliLink Create(ConnectionSettings settings);

    IReadOnlyList<string> ListSerialPorts();

    IReadOnlyList<SerialPortInfo> ListSerialPortsDetailed();
}
