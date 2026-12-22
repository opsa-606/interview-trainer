using System.Text.Json;
using InterviewTrainer.Api.Models;

namespace InterviewTrainer.Api.Storage;

public class SpeedTrainerStore
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public SpeedTrainerStore(string filePath)
    {
        _filePath = filePath;
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        if (!File.Exists(_filePath))
            File.WriteAllText(_filePath, "[]");
    }

    public List<SpeedTrainerRecord> GetAll()
    {
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<SpeedTrainerRecord>>(json, _jsonOptions) ?? new List<SpeedTrainerRecord>();
    }

    public void SaveAll(List<SpeedTrainerRecord> items)
    {
        var json = JsonSerializer.Serialize(items, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }
}