using System.Text;

namespace DaliMaster.Protocol;

public ref struct PayloadReader
{
    private readonly ReadOnlySpan<byte> _b;
    private int _i;

    public PayloadReader(ReadOnlySpan<byte> payload) { _b = payload; _i = 0; }

    public int Remaining => _b.Length - _i;
    public bool Eof => _i >= _b.Length;

    public byte U8()
    {
        if (_i + 1 > _b.Length) throw new InvalidDataException("payload underflow");
        return _b[_i++];
    }

    public ushort U16()
    {
        if (_i + 2 > _b.Length) throw new InvalidDataException("payload underflow");
        ushort v = (ushort)(_b[_i] | (_b[_i + 1] << 8)); _i += 2; return v;
    }

    public uint U32()
    {
        if (_i + 4 > _b.Length) throw new InvalidDataException("payload underflow");
        uint v = (uint)(_b[_i] | (_b[_i + 1] << 8) | (_b[_i + 2] << 16) | (_b[_i + 3] << 24));
        _i += 4; return v;
    }

    public byte[] Bytes(int n)
    {
        if (_i + n > _b.Length) throw new InvalidDataException("payload underflow");
        var r = _b.Slice(_i, n).ToArray(); _i += n; return r;
    }

    public string Str()
    {
        int len = U8();
        if (_i + len > _b.Length) throw new InvalidDataException("string underflow");
        string s = Encoding.UTF8.GetString(_b.Slice(_i, len)); _i += len; return s;
    }

    public byte[] Rest() { var r = _b[_i..].ToArray(); _i = _b.Length; return r; }
}
