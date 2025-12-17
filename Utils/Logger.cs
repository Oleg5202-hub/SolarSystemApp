using System;
using System.IO;
using System.Text.Json;

namespace SolarSystemApp.Utils
{
    public enum LogLevel { Info, Warn, Error, Fatal }

    public static class Logger
    {
        private static readonly string LogFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs.json");

        public static void Log(string message, LogLevel level = LogLevel.Info, string source = null)
        {
            var entry = new
            {
                time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                level = level.ToString(),
                source = source ?? "SolarSystemApp",
                message
            };

            try
            {
                var json = JsonSerializer.Serialize(entry);
                File.AppendAllText(LogFile, json + Environment.NewLine);
            }
            catch
            {
                // Навмисно без повторного кидання: логер не має падати застосунок
            }
        }
    }
}
