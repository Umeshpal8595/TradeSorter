using Serilog;
using System;
using System.IO;
using System.Windows;

namespace TradeSorter
{
    public partial class App : Application
    {
        public App()
        {
            ConfigureLogging();
        }

        private void ConfigureLogging()
        {
            var logDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TradeSorter",
                "Logs");

            Directory.CreateDirectory(logDir);

            var logFile = Path.Combine(logDir, "tradesorter-.log");

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    logFile,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,
                    outputTemplate:
                        "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message}{NewLine}{Exception}")
                .CreateLogger();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            DispatcherUnhandledException += OnDispatcherUnhandledException;

            Log.Information("TradeSorter application started");

            var mainWindow = new MainWindow
            {
                DataContext = new TradeViewModel()
            };

            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.Information("TradeSorter application shutting down");
            Log.CloseAndFlush();
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Log.Fatal(e.ExceptionObject as Exception, "Unhandled AppDomain exception");
        }

        private void OnDispatcherUnhandledException(
            object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Fatal(e.Exception, "Unhandled UI exception");
            e.Handled = true;
        }
    }
}
