namespace DaliMaster.Protocol;

public sealed class Frame
{
    public const byte ProtocolVersion = 0x01;

    public byte Version { get; init; } = ProtocolVersion;
    public MessageType Type { get; init; }
    public FrameFlags Flags { get; init; }
    public ushort Seq { get; init; }
    public byte[] Payload { get; init; } = Array.Empty<byte>();

    public bool IsResponse => Flags.HasFlag(FrameFlags.Response);
    public bool IsEvent    => Flags.HasFlag(FrameFlags.Event);
    public bool IsError    => Flags.HasFlag(FrameFlags.Error);

    public static Frame Request(MessageType type, ushort seq, byte[]? payload = null) =>
        new() { Type = type, Flags = FrameFlags.None, Seq = seq, Payload = payload ?? Array.Empty<byte>() };

    public override string ToString() =>
        $"{Type} flags={Flags} seq={Seq} len={Payload.Length}";
}
