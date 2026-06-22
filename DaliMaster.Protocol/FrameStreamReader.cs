namespace DaliMaster.Protocol;

public sealed class FrameStreamReader
{
    private readonly List<byte> _buffer = new(256);

    public IEnumerable<Frame> Feed(ReadOnlySpan<byte> data)
    {
        var frames = new List<Frame>();
        foreach (byte b in data)
        {
            if (b == 0x00)
            {
                if (_buffer.Count > 0)
                {
                    var f = FrameCodec.Decode(_buffer.ToArray());
                    if (f is not null) frames.Add(f);
                    _buffer.Clear();
                }
            }
            else
            {
                _buffer.Add(b);
                if (_buffer.Count > FrameCodec.MaxPayload + 64) _buffer.Clear(); 
            }
        }
        return frames;
    }

    public void Reset() => _buffer.Clear();
}
