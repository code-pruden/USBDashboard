using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using System.Diagnostics;
using System;
using System.Threading.Tasks;

namespace USBDashboard.Desktop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        
        Dispatcher.UIThread.UnhandledException += (sender, args) =>
        {
            System.Diagnostics.Debug.WriteLine("=== UI THREAD CRASH ===");
            System.Diagnostics.Debug.WriteLine(args.Exception.ToString());
            args.Handled = true; // Prevent process termination
        };

        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            Debug.WriteLine("UNHANDLED DOMAIN EXCEPTION:");
            Debug.WriteLine(e.ExceptionObject);
        };

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}