namespace DaliMaster.Core.Dali;

public sealed class DaliFrame
{
    public byte[] Data { get; }
    public bool   Twice { get; init; }
    public bool   ExpectAnswer { get; init; }

    public int Bits => Data.Length * 8;

    public DaliFrame(params byte[] data)
    {
        if (data.Length is < 1 or > 3) throw new ArgumentException("DALI frame = 1..3 byte");
        Data = data;
    }

    public static DaliFrame Cmd16(byte addr, byte opcode, bool twice = false, bool expect = false)
        => new(addr, opcode) { Twice = twice, ExpectAnswer = expect };

    public static DaliFrame Query16(byte addr, byte opcode)
        => new(addr, opcode) { ExpectAnswer = true };

    public override string ToString() => Bits + "bit " + string.Join(" ", Data.Select(b => b.ToString("X2")));
}
