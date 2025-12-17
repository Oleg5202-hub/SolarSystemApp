using System.IO;
using System.Text.Json;
using SolarSystemApp.Models;

namespace SolarSystemApp.Utils
{
    public static class DataStorage
    {
        private static readonly string FilePath = "simulation.json";

        // Збереження стану у файл
        public static void Save(SimulationSnapshot snapshot)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(snapshot, options);
            File.WriteAllText(FilePath, json);
        }

        // Завантаження стану з файлу
        public static SimulationSnapshot Load()
        {
            if (!File.Exists(FilePath))
                return null;

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<SimulationSnapshot>(json);
        }
    }
}
