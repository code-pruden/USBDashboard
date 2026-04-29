using Avalonia.Threading;
using Device.Core;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace USBDashboard.Desktop.ViewModels;

public class DeviceViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string PortName { get; }

    private double _currentValue;
    public double CurrentValue
    {
        get => _currentValue;
        private set
        {
            _currentValue = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(CurrentValue)));
        }
    }

    public ObservableCollection<double> Values { get; } = new();
    public ISeries[] Series { get; }

    public DeviceViewModel(string portName, DeviceSession session)
    {
        PortName = portName;

        // ✅ Chart setup happens ONCE
        Series =
        [            new LineSeries<double>
            {
                Values = Values,
                GeometrySize = 0
            }
        ];

        // ✅ THIS IS WHERE YOUR CODE GOES
        session.ValueReceived += value =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                System.Diagnostics.Debug.WriteLine($"UI update: {value}, total points={Values.Count}");
                CurrentValue = value;   // ✅ Text updates
                Values.Add(value);      // ✅ Chart updates

                if (Values.Count > 300)
                    Values.RemoveAt(0);
            });
        };
    }
}