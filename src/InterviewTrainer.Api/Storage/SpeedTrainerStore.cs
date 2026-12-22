using System.Text.Json;
using InterviewTrainer.Api.Models;

namespace InterviewTrainer.Api.Storage;

public class SpeedTrainerStore
{
    private readonly string _filePath;
    private readonly object _lock = new();
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public SpeedTrainerStore(string filePath)
    {
        _filePath = filePath;
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        lock (_lock)
        {
            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }
    }

    public List<SpeedTrainerRecord> GetAll()
    {
        lock (_lock)
        {
            try
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<SpeedTrainerRecord>>(json, _jsonOptions)
                       ?? new List<SpeedTrainerRecord>();
            }
            catch (JsonException)
            {
                File.WriteAllText(_filePath, "[]");
                return new List<SpeedTrainerRecord>();
            }
            catch (IOException)
            {
                return new List<SpeedTrainerRecord>();
            }
        }
    }

    public void SaveAll(List<SpeedTrainerRecord> items)
    {
        lock (_lock)
        {
            var json = JsonSerializer.Serialize(items, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}