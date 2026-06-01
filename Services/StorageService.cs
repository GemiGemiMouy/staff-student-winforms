using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using staffmanagement.Models;

namespace staffmanagement.Services
{
    public class StorageService
    {
        private readonly string _filePath;

        public StorageService(string fileName = "records.json")
        {
            // Place it in the application's base directory so it is self-contained.
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        public List<Record> LoadRecords()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return GetSampleData();
                }

                string json = File.ReadAllText(_filePath);
                var records = JsonSerializer.Deserialize<List<Record>>(json);
                return records ?? GetSampleData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading records: {ex.Message}");
                return GetSampleData();
            }
        }

        public void SaveRecords(List<Record> records)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(records, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving records: {ex.Message}");
            }
        }

        private List<Record> GetSampleData()
        {
            // Provide some default nice records for first launch to show off the visual styling.
            var samples = new List<Record>
            {
                new Record { Name = "Sophia Martinez", Age = 21, Role = "Student" },
                new Record { Name = "Ethan Gallagher", Age = 32, Role = "Teacher" },
                new Record { Name = "Olivia Chen", Age = 19, Role = "Student" },
                new Record { Name = "Marcus Vance", Age = 45, Role = "Administrator" },
                new Record { Name = "Amara Okoye", Age = 28, Role = "Developer" }
            };
            SaveRecords(samples);
            return samples;
        }
    }
}
