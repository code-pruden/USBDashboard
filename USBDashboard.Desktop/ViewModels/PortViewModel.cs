using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace USBDashboard.Desktop.ViewModels;

public class PortViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string PortName { get; }

    private bool _isConnected;
    public bool IsConnected
    {
        get => _isConnected;
        set
        {
            System.Diagnostics.Debug.WriteLine($"[PortVM] IsConnected SETTER called for {PortName} -> {_isConnected} -> {value}");

            if (_isConnected == value) return;
            _isConnected = value;
            PropertyChanged?.Invoke(this, new(nameof(IsConnected)));
        }
    }

    public string ButtonText =>
        IsConnected ? $"{PortName} (Connected)" : PortName;

    public PortViewModel(string portName)
    {
        PortName = portName;
    }
}