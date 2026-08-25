using System;
using System.IO;
using System.Text.Json;

namespace Speed_Widget
{
    public class AppSettings
    {
        public double WindowTop { get; set; } = 100;
        public double WindowLeft { get; set; } = 100;
        public string BackgroundColor { get; set; } = "#CC000000";
        public string TextColor { get; set; } = "#FFFFFF";
        public bool AlwaysOnTop { get; set; } = true;
        public bool StartWithWindows { get; set; } = false;
        public bool IsLocked { get; set; } = false;
    }

    public static class SettingsManager
    {
        // This generates a path like: C:\Users\YourName\AppData\Local\Speed_Widget\Settings.json
        private static string GetFilePath()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Speed_Widget");
            
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
                
            return Path.Combine(folder, "Settings.json");
        }

        public static AppSettings Load()
        {
            string filePath = GetFilePath();
            if (!File.Exists(filePath)) return new AppSettings();
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }

        public static void Save(AppSettings settings)
        {
            string filePath = GetFilePath();
            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}