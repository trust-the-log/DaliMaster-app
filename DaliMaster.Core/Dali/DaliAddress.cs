namespace DaliMaster.Core.Dali;

public static class DaliAddress
{
    public const byte BroadcastLevel   = 0xFE; // broadcast, S=0
    public const byte BroadcastCommand = 0xFF; // broadcast, S=1

    public static byte ShortLevel(int a)    => (byte)((a << 1) & 0xFE);
    public static byte ShortCommand(int a)  => (byte)(((a << 1) & 0xFE) | 0x01);
    public static byte GroupLevel(int g)    => (byte)(0x80 | ((g & 0x0F) << 1));
    public static byte GroupCommand(int g)  => (byte)(0x80 | ((g & 0x0F) << 1) | 0x01);
}
