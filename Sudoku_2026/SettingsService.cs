using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Sudoku_2026
{
    public class SettingsService
    {
        private readonly string _path;

        public double FontSize { get; set; } = 20;
        public string FontFamily { get; set; } = "Segoe UI";
        public double Margin { get; set; } = 10;

        private class Dto { public double FontSize { get; set; } public string FontFamily { get; set; } public double Margin { get; set; } }

        public SettingsService()
        {
            try
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var dir = System.IO.Path.Combine(appData, "Sudoku_2026");
                Directory.CreateDirectory(dir);
                _path = System.IO.Path.Combine(dir, "settings.json");
            }
            catch
            {
                _path = null;
            }
        }

        public void Load()
        {
            try
            {
                if (string.IsNullOrEmpty(_path) || !File.Exists(_path)) return;
                var json = File.ReadAllText(_path, Encoding.UTF8);
                var dto = JsonSerializer.Deserialize<Dto>(json);
                if (dto == null) return;
                FontSize = dto.FontSize > 0 ? dto.FontSize : FontSize;
                FontFamily = !string.IsNullOrEmpty(dto.FontFamily) ? dto.FontFamily : FontFamily;
                Margin = dto.Margin >= 0 ? dto.Margin : Margin;
            }
            catch
            {
                // ignore
            }
        }

        public void Save()
        {
            try
            {
                if (string.IsNullOrEmpty(_path)) return;
                var dto = new Dto { FontSize = FontSize, FontFamily = FontFamily, Margin = Margin };
                var opt = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(dto, opt);
                File.WriteAllText(_path, json, Encoding.UTF8);
            }
            catch
            {
                // ignore
            }
        }
    }
}
