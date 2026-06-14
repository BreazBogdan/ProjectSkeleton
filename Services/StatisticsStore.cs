using System.Text.Json;
using TheAdventure.Models;

namespace TheAdventure.Services;

// Reads/writes GameStatistics as a JSON file under the per-user local app data
// folder, so it survives between runs without being committed or wiped by a
// clean rebuild.
public sealed class StatisticsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    private readonly string _filePath;

    public StatisticsStore()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WordleSdl");
        _filePath = Path.Combine(folder, "stats.json");
    }

    // Returns the saved stats, or a fresh record on first run. A corrupt file
    // shouldn't stop anyone from playing, so we just start clean in that case.
    public async Task<GameStatistics> LoadAsync()
    {
        if (!File.Exists(_filePath))
            return new GameStatistics();

        try
        {
            string json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<GameStatistics>(json) ?? new GameStatistics();
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            return new GameStatistics();
        }
    }

    public async Task SaveAsync(GameStatistics statistics)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (directory is not null)
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(statistics, SerializerOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }
}
