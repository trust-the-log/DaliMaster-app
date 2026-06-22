using System.IO.Ports;
using DaliMaster.Core.Abstractions;

namespace DaliMaster.Transport;

public sealed class SerialLink : IDaliLink
{
    private readonly string _port;
    private readonly int _baud;
    private SerialPort? _sp;
    private readonly byte[] _rx = new byte[1024];

    public SerialLink(string port, int baud) { _port = port; _baud = baud; }

    public string Description => $"USB {_port}";
    public bool IsConnected => _sp?.IsOpen ?? false;

    public event EventHandler<bool>? ConnectionChanged;
    public event EventHandler<ReadOnlyMemory<byte>>? BytesReceived;

    public Task ConnectAsync(CancellationToken ct = default)
    {
        _sp = new SerialPort(_port, _baud) { ReadTimeout = 200, WriteTimeout = 1000 };
        _sp.Open();
        _sp.DataReceived += OnData;
        ConnectionChanged?.Invoke(this, true);
        return Task.CompletedTask;
    }

    private void OnData(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            var sp = _sp; if (sp is null) return;
            int n;
            while (sp.IsOpen && sp.BytesToRead > 0 && (n = sp.Read(_rx, 0, Math.Min(_rx.Length, sp.BytesToRead))) > 0)
                BytesReceived?.Invoke(this, new ReadOnlyMemory<byte>(_rx, 0, n));
        }
        catch { /* error */ }
    }

    public Task SendAsync(ReadOnlyMemory<byte> data, CancellationToken ct = default)
    {
        var sp = _sp ?? throw new InvalidOperationException("non connesso");
        var arr = data.ToArray();
        sp.Write(arr, 0, arr.Length);
        return Task.CompletedTask;
    }

    public Task DisconnectAsync()
    {
        if (_sp != null)
        {
            try { _sp.DataReceived -= OnData; if (_sp.IsOpen) _sp.Close(); } catch { }
            _sp.Dispose(); _sp = null;
            ConnectionChanged?.Invoke(this, false);
        }
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync() => await DisconnectAsync();
}
