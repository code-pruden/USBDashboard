namespace Device.Core;

public interface IUsbTransport : IDisposable
{
    Task OpenAsync();
    Task<byte[]> ReadAsync(CancellationToken ct = default);
    Task WriteAsync(byte[] data, CancellationToken ct = default);
    bool IsOpen { get; }
}