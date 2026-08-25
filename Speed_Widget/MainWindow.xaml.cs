using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace Speed_Widget
{
    public partial class MainWindow : Window
    {
        private NetworkMonitor _networkMonitor;
        private DispatcherTimer _timer;

        // FIX 2: We assigned a default value so Visual Studio stops worrying about it being null.
        public AppSettings CurrentSettings { get; private set; } = new AppSettings();

        public MainWindow()
        {
            InitializeComponent();
            LoadAndApplySettings();

            _networkMonitor = new NetworkMonitor();

            // 1-second update interval to sync with Windows
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        public void LoadAndApplySettings()
        {
            CurrentSettings = SettingsManager.Load();

            // Apply physical window properties
            this.Top = CurrentSettings.WindowTop;
            this.Left = CurrentSettings.WindowLeft;
            this.Topmost = CurrentSettings.AlwaysOnTop;

            // Apply visual colors
            var converter = new System.Windows.Media.BrushConverter();
            WidgetBorder.Background = (System.Windows.Media.Brush)converter.ConvertFromString(CurrentSettings.BackgroundColor)!;
            TxtDownload.Foreground = (System.Windows.Media.Brush)converter.ConvertFromString(CurrentSettings.TextColor)!;
            TxtUpload.Foreground = (System.Windows.Media.Brush)converter.ConvertFromString(CurrentSettings.TextColor)!;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            // Fetch speed and update UI text
            var speeds = _networkMonitor.GetSpeedAndReset();
            TxtDownload.Text = $"↓ {_networkMonitor.FormatSpeed(speeds.DownloadBytesPerSec)}";
            TxtUpload.Text = $"↑ {_networkMonitor.FormatSpeed(speeds.UploadBytesPerSec)}";
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Allow dragging only if the widget isn't locked
            if (e.ButtonState == MouseButtonState.Pressed && !CurrentSettings.IsLocked)
            {
                this.DragMove();

                // Save the new position automatically after dragging
                CurrentSettings.WindowTop = this.Top;
                CurrentSettings.WindowLeft = this.Left;
                SettingsManager.Save(CurrentSettings);
            }
        }

        public void ResetPosition()
        {
            // Failsafe to bring the widget back to the top-left of the main screen
            this.Top = 100;
            this.Left = 100;
            CurrentSettings.WindowTop = this.Top;
            CurrentSettings.WindowLeft = this.Left;
            SettingsManager.Save(CurrentSettings);
        }

        // --------------------------------------------------------
        // Context Menu (Right-Click) Handlers
        // --------------------------------------------------------

        private void MenuSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(this);
            settingsWindow.ShowDialog();
        }

        private void MenuExit_Click(object sender, RoutedEventArgs e)
        {
            // FIX 1: We explicitly added "System.Windows." so it knows exactly which Application to close.
            System.Windows.Application.Current.Shutdown();
        }
    }
}