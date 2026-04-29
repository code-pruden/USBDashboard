using System;
using System.Globalization;
using System.IO.Ports;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
namespace Device.Core;

public class DeviceSession : IDisposable
{   
    public string PortName { get; }
    private readonly SerialPort _serialPort;
    private readonly StringBuilder _rxBuffer = new();

    private CancellationTokenSource _cts = new();
    private Task? _readTask;

    public event Action<double>? ValueReceived;


    public DeviceSession(string portName)
    {
        PortName = portName;

        _serialPort = new SerialPort(portName, 115200)
        {
            NewLine = "\n",
            ReadTimeout = 500
        };
    }


    private static void Log(string message)
    {
        Debug.WriteLine($"[DeviceSession] {message}");
    }

    public Task StartAsync()
    {

        Log("StartAsync called");

        _serialPort.Open();
        Log("SerialPort opened successfully");

        _readTask = Task.Run(ReadLoopAsync, _cts.Token);
        Log("ReadLoopAsync started");

        return Task.CompletedTask;
    }

    private async Task ReadLoopAsync()
    {
        Log("RX loop entered");
        var buffer = new byte[256];

        while (_serialPort.IsOpen)
        {
            try
            {
                int count = await _serialPort.BaseStream.ReadAsync(buffer, 0, buffer.Length);
                if (count <= 0) continue;


                Log($"RX bytes: {count}");

                var text = Encoding.ASCII.GetString(buffer, 0, count);
                Log($"RX raw: [{text.Replace("\r", "\\r").Replace("\n", "\\n")}]");

                ProcessIncomingText(text);
            }
            catch
            {
                break;
            }
        }
    }

    private void ProcessIncomingText(string chunk)
    {
        _rxBuffer.Append(chunk);

        while (true)
        {
            var buf = _rxBuffer.ToString();
            int idx = buf.IndexOf('\n');
            if (idx < 0)
                break;

            var line = buf[..idx].Trim();
            _rxBuffer.Remove(0, idx + 1);

            if (string.IsNullOrWhiteSpace(line))
                continue;

            Log($"RX line: [{line}]");

            if (double.TryParse(
                line,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var value))
            {
                Log($"Parsed value: {value}");
                ValueReceived?.Invoke(value);
            }
            else
            {
                Log($"Ignored non-numeric line: [{line}]");
            }
        }
    }
    public void Dispose()
    {
        try
        {
            _cts.Cancel();

            if (_serialPort.IsOpen)
                _serialPort.Close();

            _serialPort.Dispose();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[DeviceSession] Dispose error: {ex}");
        }
    }
}