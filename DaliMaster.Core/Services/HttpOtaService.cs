using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace DaliMaster.Core.Services;

/// <summary>
/// Aggiornamento firmware via la pagina web del gateway (POST del .bin grezzo su
/// http://host/update). Stesso meccanismo dell'upload da browser; richiede
/// connettività IP col dispositivo.
/// </summary>
public sealed class HttpOtaService
{
    public async Task UpdateAsync(string host, string binPath,
                                  IProgress<double>? progress = null, CancellationToken ct = default)
    {
        byte[] fw = await File.ReadAllBytesAsync(binPath, ct);
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        using var content = new ProgressStreamContent(fw, 8192, progress);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        string url = $"http://{host}/update";
        using var resp = await client.PostAsync(url, content, ct);
        resp.EnsureSuccessStatusCode();
    }

    private sealed class ProgressStreamContent : HttpContent
    {
        private readonly byte[] _data;
        private readonly int _chunk;
        private readonly IProgress<double>? _p;

        public ProgressStreamContent(byte[] data, int chunk, IProgress<double>? p)
        { _data = data; _chunk = chunk; _p = p; }

        protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            int off = 0;
            while (off < _data.Length)
            {
                int n = Math.Min(_chunk, _data.Length - off);
                await stream.WriteAsync(_data.AsMemory(off, n));
                await stream.FlushAsync();
                off += n;
                _p?.Report((double)off / _data.Length);
            }
        }

        protected override bool TryComputeLength(out long length)
        {
            length = _data.Length;
            return true;
        }
    }
}
