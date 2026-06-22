namespace DaliMaster.Protocol;

public static class Cobs
{
    public static byte[] Encode(ReadOnlySpan<byte> input)
    {
        var output = new byte[input.Length + input.Length / 254 + 2];
        int codeIndex = 0, writeIndex = 1;
        byte code = 1;

        foreach (byte b in input)
        {
            if (b != 0)
            {
                output[writeIndex++] = b;
                if (++code != 0xFF) continue;
            }
            output[codeIndex] = code;
            code = 1;
            codeIndex = writeIndex++;
        }
        output[codeIndex] = code;
        return output[..writeIndex];
    }

    public static byte[]? Decode(ReadOnlySpan<byte> input)
    {
        if (input.Length == 0) return null;
        var output = new byte[input.Length];
        int read = 0, write = 0;

        while (read < input.Length)
        {
            byte code = input[read++];
            if (code == 0) return null;
            for (int i = 1; i < code; i++)
            {
                if (read >= input.Length) return null;
                output[write++] = input[read++];
            }
            if (code != 0xFF && read < input.Length)
                output[write++] = 0;
        }
        return output[..write];
    }
}
