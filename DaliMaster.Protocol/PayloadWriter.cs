using System.Text;

namespace DaliMaster.Protocol;

public sealed class PayloadWriter
{
    private readonly List<byte> _b = new(32);

    public PayloadWriter U8(int v)  { _b.Add((byte)v); return this; }
    public PayloadWriter U16(int v) { _b.Add((byte)(v & 0xFF)); _b.Add((byte)((v >> 8) & 0xFF)); return this; }
    public PayloadWriter U32(long v){ for (int i = 0; i < 4; i++) _b.Add((byte)((v >> (8 * i)) & 0xFF)); return this; }
    public PayloadWriter Bytes(ReadOnlySpan<byte> s) { foreach (var x in s) _b.Add(x); return this; }

    public PayloadWriter Str(string? s)
    {
        var bytes = Encoding.UTF8.GetBytes(s ?? string.Empty);
        if (bytes.Length > 255) bytes = bytes[..255];
        _b.Add((byte)bytes.Length);
        _b.AddRange(bytes);
        return this;
    }

    public PayloadWriter Fixed(ReadOnlySpan<byte> s, int size)
    {
        for (int i = 0; i < size; i++) _b.Add(i < s.Length ? s[i] : (byte)0);
        return this;
    }

    public byte[] ToArray() => _b.ToArray();
}
