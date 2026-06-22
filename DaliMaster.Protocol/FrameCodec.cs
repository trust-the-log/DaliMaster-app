namespace DaliMaster.Protocol;

public static class FrameCodec
{
    public const int HeaderSize = 7;   
    public const int MaxPayload = 1024;

    public static byte[] Encode(Frame f)
    {
        if (f.Payload.Length > MaxPayload)
            throw new ArgumentException($"Payload {f.Payload.Length} > {MaxPayload}");

        int bodyLen = HeaderSize + f.Payload.Length;
        Span<byte> body = bodyLen <= 1056 ? stackalloc byte[bodyLen] : new byte[bodyLen];

        body[0] = f.Version;
        body[1] = (byte)f.Type;
        body[2] = (byte)f.Flags;
        body[3] = (byte)(f.Seq & 0xFF);
        body[4] = (byte)(f.Seq >> 8);
        body[5] = (byte)(f.Payload.Length & 0xFF);
        body[6] = (byte)(f.Payload.Length >> 8);
        f.Payload.CopyTo(body[HeaderSize..]);

        ushort crc = Crc16.Compute(body);

        Span<byte> full = stackalloc byte[bodyLen + 2];
        body.CopyTo(full);
        full[bodyLen]     = (byte)(crc & 0xFF);
        full[bodyLen + 1] = (byte)(crc >> 8);

        byte[] cobs = Cobs.Encode(full);
        var outBuf = new byte[cobs.Length + 1];
        cobs.CopyTo(outBuf, 0);
        outBuf[^1] = 0x00;          
        return outBuf;
    }

    public static Frame? Decode(ReadOnlySpan<byte> cobsBlock)
    {
        byte[]? raw = Cobs.Decode(cobsBlock);
        if (raw is null || raw.Length < HeaderSize + 2) return null;

        int len = raw[5] | (raw[6] << 8);
        if (raw.Length != HeaderSize + len + 2) return null;

        ushort crcCalc = Crc16.Compute(raw.AsSpan(0, HeaderSize + len));
        ushort crcRecv = (ushort)(raw[HeaderSize + len] | (raw[HeaderSize + len + 1] << 8));
        if (crcCalc != crcRecv) return null;

        var payload = new byte[len];
        Array.Copy(raw, HeaderSize, payload, 0, len);

        return new Frame
        {
            Version = raw[0],
            Type    = (MessageType)raw[1],
            Flags   = (FrameFlags)raw[2],
            Seq     = (ushort)(raw[3] | (raw[4] << 8)),
            Payload = payload,
        };
    }
}
