using System.Windows;

namespace Speed_Widget
{
    public partial class SettingsWindow : Window
    {
        private MainWindow _mainWindow;
        private AppSettings _settings;

        public SettingsWindow(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _settings = SettingsManager.Load();

            ChkAlwaysOnTop.IsChecked = _settings.AlwaysOnTop;
            ChkLockPosition.IsChecked = _settings.IsLocked;
            ChkStartWithWindows.IsChecked = _settings.StartWithWindows;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _settings.AlwaysOnTop = ChkAlwaysOnTop.IsChecked ?? true;
            _settings.IsLocked = ChkLockPosition.IsChecked ?? false;
            _settings.StartWithWindows = ChkStartWithWindows.IsChecked ?? false;

            SettingsManager.Save(_settings);
            StartupManager.SetStartup(_settings.StartWithWindows);
            _mainWindow.LoadAndApplySettings();
            this.Close();
        }
    }
}