namespace DaliMaster.Core.Abstractions;

public interface IDaliLink : IAsyncDisposable
{
    string Description { get; }
    bool   IsConnected { get; }

    event EventHandler<bool>? ConnectionChanged;
    event EventHandler<ReadOnlyMemory<byte>>? BytesReceived;

    Task ConnectAsync(CancellationToken ct = default);
    Task DisconnectAsync();
    Task SendAsync(ReadOnlyMemory<byte> data, CancellationToken ct = default);
}
