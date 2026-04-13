using Domain;
using System.Text.Json;

namespace Infrastructure;

/**
 * [LAYER: INFRASTRUCTURE]
 */

/// <summary>
/// MonoGame adapter for IStoragePort - handles high score persistence
/// </summary>
public class StoragePortAdapter : IStoragePort
{
    private const string DataFileName = "highscores.json";
    
    public async Task SaveHighScores(List<HighScoreEntry> scores)
    {
        try
        {
            var json = JsonSerializer.Serialize(scores, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            
            var appDataDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dirPath = Path.Combine(appDataDir, "1942Game");
            
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
            
            var filePath = Path.Combine(dirPath, DataFileName);
            
            await File.WriteAllTextAsync(filePath, json);
        }
        catch (Exception)
        {
            // Silently fail on save errors
        }
    }
    
    public async Task<List<HighScoreEntry>> LoadHighScores()
    {
        try
        {
            var appDataDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dirPath = Path.Combine(appDataDir, "1942Game");
            var filePath = Path.Combine(dirPath, DataFileName);
            
            if (!File.Exists(filePath))
            {
                return new List<HighScoreEntry>();
            }
            
            var json = await File.ReadAllTextAsync(filePath);
            var scores = JsonSerializer.Deserialize<List<HighScoreEntry>>(json);
            
            return scores ?? new List<HighScoreEntry>();
        }
        catch (Exception)
        {
            return new List<HighScoreEntry>();
        }
    }
}