using System.IO.Ports;

namespace Device.Transport;

public static class UsbDeviceEnumerator
{
    public static IReadOnlyList<string> GetSerialPorts()
    {
        return SerialPort.GetPortNames()
                         .OrderBy(p => p)
                         .ToList();
    }
}