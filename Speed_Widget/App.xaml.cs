using System;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using Application = System.Windows.Application;

namespace Speed_Widget
{
    public partial class App : Application
    {
        private NotifyIcon? _notifyIcon;
        private MainWindow? _mainWindow;
        private static Mutex? _mutex; // This is our lock

        protected override void OnStartup(StartupEventArgs e)
        {
            // Check if the app is already running
            _mutex = new Mutex(true, "Speed_Widget_SingleInstance", out bool createdNew);
            if (!createdNew)
            {
                Current.Shutdown(); // Close immediately if already running
                return;
            }

            base.OnStartup(e);

            _mainWindow = new MainWindow();
            _mainWindow.Show();

            InitializeTrayIcon();
        }

        private void InitializeTrayIcon()
        {
            _notifyIcon = new NotifyIcon
            {
                Icon = System.Drawing.SystemIcons.Information,
                Visible = true,
                Text = "Speed Widget"
            };

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Open Settings", null, (s, args) => OpenSettings());
            contextMenu.Items.Add("Reset Position", null, (s, args) => _mainWindow?.ResetPosition());
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add("Exit", null, (s, args) => ShutdownApp());

            _notifyIcon.ContextMenuStrip = contextMenu;
        }

        private void OpenSettings()
        {
            if (_mainWindow != null)
            {
                var settingsWindow = new SettingsWindow(_mainWindow);
                settingsWindow.ShowDialog();
            }
        }

        private void ShutdownApp()
        {
            _notifyIcon?.Dispose();
            Current.Shutdown();
        }
    }
}