using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Sudoku_2026
{
    public class StatsService
    {
        private readonly string _path;

        public int CompletedCount { get; private set; }
        public DateTime LastWin { get; private set; }

        private class Dto { public int CompletedCount { get; set; } public DateTime LastWin { get; set; } }

        public StatsService()
        {
            try
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var dir = System.IO.Path.Combine(appData, "Sudoku_2026");
                Directory.CreateDirectory(dir);
                _path = System.IO.Path.Combine(dir, "stats.json");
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
                if (string.IsNullOrEmpty(_path) || !File.Exists(_path))
                {
                    CompletedCount = 0;
                    LastWin = DateTime.MinValue;
                    return;
                }
                var json = File.ReadAllText(_path, Encoding.UTF8);
                var dto = JsonSerializer.Deserialize<Dto>(json);
                if (dto == null)
                {
                    CompletedCount = 0;
                    LastWin = DateTime.MinValue;
                    return;
                }
                CompletedCount = dto.CompletedCount;
                LastWin = dto.LastWin;
            }
            catch
            {
                CompletedCount = 0;
                LastWin = DateTime.MinValue;
            }
        }

        public void Save()
        {
            try
            {
                if (string.IsNullOrEmpty(_path)) return;
                var dto = new Dto { CompletedCount = CompletedCount, LastWin = LastWin };
                var opt = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(dto, opt);
                File.WriteAllText(_path, json, Encoding.UTF8);
            }
            catch
            {
                // ignore
            }
        }

        public void Increment()
        {
            CompletedCount++;
            LastWin = DateTime.Now;
            Save();
        }

        public void Reset()
        {
            CompletedCount = 0;
            LastWin = DateTime.MinValue;
            Save();
        }
    }
}
