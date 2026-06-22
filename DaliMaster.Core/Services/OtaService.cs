namespace DaliMaster.Core.Services;

public sealed class OtaService
{
    private readonly DaliLinkClient _c;
    public OtaService(DaliLinkClient c) => _c = c;

    private const int ChunkSize = 512;

    /// <summary>Carica un firmware .bin sull'ESP32 via protocollo. progress: 0..1.</summary>
    public async Task UpdateAsync(string binPath, IProgress<double>? progress = null, CancellationToken ct = default)
    {
        byte[] fw = await File.ReadAllBytesAsync(binPath, ct);
        if (!await _c.OtaBeginAsync((uint)fw.Length, ct)) throw new InvalidOperationException("OTA begin rifiutato");

        uint offset = 0;
        while (offset < fw.Length)
        {
            ct.ThrowIfCancellationRequested();
            int len = Math.Min(ChunkSize, fw.Length - (int)offset);
            var chunk = new byte[len];
            Array.Copy(fw, offset, chunk, 0, len);
            var pr = await _c.OtaDataAsync(offset, chunk, ct);
            if (!pr.Ok) { await _c.OtaAbortAsync(ct); throw new InvalidOperationException($"OTA write fallita @ {offset}"); }
            offset += (uint)len;
            progress?.Report((double)offset / fw.Length);
        }
        if (!await _c.OtaEndAsync(ct)) throw new InvalidOperationException("OTA end fallita");
    }
}
