namespace DaliMaster.Core.Messages;

public enum CommState : byte { Idle = 0, Scanning = 1, WaitingUser = 2, Done = 3, Error = 4 }
public enum MonitorDirection : byte { Forward = 0, Backward = 1 }

public sealed record PingResult(uint UptimeMs, uint FreeHeap);
public sealed record DeviceInfo(byte ProtocolVersion, byte FwMajor, byte FwMinor, uint Caps, byte MaxLamps, byte MaxGroups, string IdfVersion, string Name);
public sealed record DaliReply(bool HasAnswer, byte Answer);
public sealed record ScanHit(byte Address, byte Status, byte Level);
public sealed record CommStatusDto(CommState State, byte Found, byte Remaining, uint Random);
public sealed record LampInfo(byte Address, byte Level, string Name);
public sealed record NetInfo(bool StaConnected, string Ip, string ApSsid);
public sealed record NetStaResult(bool Ok, string Ip);
public sealed record MonitorFrameDto(uint TimestampUs, MonitorDirection Direction, byte[] Data);
public sealed record Heartbeat(uint UptimeMs, uint FreeHeap, bool BusOk);
public sealed record LogEvent(byte Level, string Message);
public sealed record OtaProgress(bool Ok, uint Received);

/// <summary>Identità di un dispositivo indirizzato letta dal bus.</summary>
public sealed record DeviceIdentity(
    byte Address, int DeviceType, int Version, string Gtin,
    int FwMajor, int FwMinor, byte Status, bool Online);
