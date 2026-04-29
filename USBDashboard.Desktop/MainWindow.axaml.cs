using Avalonia.Controls;
using Avalonia.Interactivity;
using USBDashboard.Desktop.ViewModels;
using System.Threading.Tasks;
using System;
using Avalonia.LogicalTree;
using System.Linq;
using Avalonia.Controls.Primitives;


namespace USBDashboard.Desktop;

public partial class MainWindow : Window
{
    private MainWindowViewModel VM => (MainWindowViewModel)DataContext!;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
        

    }
    private async void PortChecked(object? sender, RoutedEventArgs e)
    {
        if (sender is ToggleButton tb &&
            tb.DataContext is PortViewModel portVm)
        {
            try
            {
                await ((MainWindowViewModel)DataContext!)
                    .ToggleConnectionAsync(portVm);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                tb.IsChecked = false; // rollback on failure
            }
        }
    }

    private async void PortUnchecked(object? sender, RoutedEventArgs e)
    {
        if (sender is ToggleButton tb &&
            tb.DataContext is PortViewModel portVm)
        {
            try
            {
                await ((MainWindowViewModel)DataContext!)
                    .ToggleConnectionAsync(portVm);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                tb.IsChecked = true; // rollback on failure
            }
        }
    }
    private async void Connect_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is ToggleButton tb &&
            tb.DataContext is PortViewModel portVm)
        {
            try
            {
                await ((MainWindowViewModel)DataContext!)
                    .ToggleConnectionAsync(portVm); // ✅ NOT ButtonText
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"FATAL Connect_Click exception:\n{ex}");
                portVm.IsConnected = false; // rollback
            }
        }
    }
}
