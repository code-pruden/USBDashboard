using System.IO.Ports;
using Device.Core;
namespace Device.Transport;

public sealed class CdcUsbTransport : IUsbTransport
{
    private readonly SerialPort _port;

    public bool IsOpen => _port.IsOpen;

    public CdcUsbTransport(string portName, int baudRate = 115200)
    {
        _port = new SerialPort(portName, baudRate)
        {
            ReadTimeout = 2000,
            WriteTimeout = 2000,
            NewLine = "\n"
        };
    }

    public Task OpenAsync()
        => Task.Run(() => _port.Open());

    public Task<byte[]> ReadAsync(CancellationToken ct = default)
        => Task.Run(() =>
        {
            var buffer = new byte[64];
            int count = _port.Read(buffer, 0, buffer.Length);
            return buffer[..count];
        }, ct);

    public Task WriteAsync(byte[] data, CancellationToken ct = default)
        => Task.Run(() => _port.Write(data, 0, data.Length), ct);

    public void Dispose()
    {
        if (_port.IsOpen)
            _port.Close();
    }
}