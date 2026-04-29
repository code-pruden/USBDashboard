using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Device.Transport;
using Device.Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections.Specialized;


namespace USBDashboard.Desktop.ViewModels;

public class MainWindowViewModel
{
    private readonly List<DeviceSession> _sessions = new();
    public ObservableCollection<PortViewModel> AvailablePorts { get; } = new();
    public ObservableCollection<DeviceViewModel> Devices { get; } = new();

    public MainWindowViewModel()
    {
        AvailablePorts.CollectionChanged += AvailablePorts_CollectionChanged;
    
        RefreshPorts();
    }

    public void RefreshPorts()
    {
        AvailablePorts.Clear();


        foreach (var port in UsbDeviceEnumerator.GetSerialPorts())
            AvailablePorts.Add(new PortViewModel(port));
    }
    private void AvailablePorts_CollectionChanged(    object? sender,    NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems == null) return;

        foreach (var item in e.NewItems)
        {
            if (item is PortViewModel portVm)
            {
                System.Diagnostics.Trace.WriteLine(
                    $"[MainVM] Subscribing to {portVm.PortName}");

                portVm.PropertyChanged += OnPortPropertyChanged;
            }
        }
    }

   // ✅ THIS is the ConnectAsync your error complains about
    public async Task ConnectAsync(string port)
    {
        if (Devices.Any(d => d.PortName == port))
            return;
        var session = new Device.Core.DeviceSession(port);
        var vm = new DeviceViewModel(port, session);

        Devices.Add(vm);
        await session.StartAsync();
    }
    public async Task ToggleConnectionAsync(PortViewModel portVm)
    {
        if (!portVm.IsConnected)
        {
            var session = new DeviceSession(portVm.PortName); // ✅ RAW
            var deviceVm = new DeviceViewModel(portVm.PortName, session);

            _sessions.Add(session);
            Devices.Add(deviceVm);

            await session.StartAsync();
            portVm.IsConnected = true;
        }
        else
        {
            var device = Devices.FirstOrDefault(d => d.PortName == portVm.PortName);
            if (device != null)
                Devices.Remove(device);

            var session = _sessions.FirstOrDefault(s => s.PortName == portVm.PortName);
            session?.Dispose();
            _sessions.Remove(session!);

            portVm.IsConnected = false;
        }
    }
    private void OnPortPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not PortViewModel portVm)
            return;

        if (e.PropertyName != nameof(PortViewModel.IsConnected))
            return;

        System.Diagnostics.Debug.WriteLine($"IsConnected changed: {portVm.PortName} → {portVm.IsConnected}");

        if (portVm.IsConnected)
        {
            _ = ConnectAsync(portVm.PortName);
        }
        else
        {
            Disconnect(portVm);
        }
    }
    private void Disconnect(PortViewModel portVm)
    {
        System.Diagnostics.Debug.WriteLine($"Disconnecting from {portVm.PortName}");

        // Remove device VM (graph, values, etc.)
        var deviceVm = Devices.FirstOrDefault(d => d.PortName == portVm.PortName);
        if (deviceVm != null)
            Devices.Remove(deviceVm);

        // Find and dispose the session
        var session = _sessions.FirstOrDefault(s => s.PortName == portVm.PortName);
        if (session != null)
        {
            session.Dispose();
            _sessions.Remove(session);
        }
    }
}