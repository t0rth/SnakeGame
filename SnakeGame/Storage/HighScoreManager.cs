using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using SnakeGame.Models;

namespace SnakeGame.Storage;

/// <summary>
/// Реализация IScoreStorage на JSON (аналог CEnemyTemplateList из лабы 1).
/// Список приватный, доступ через методы.
/// </summary>
public class HighScoreManager : IScoreStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private List<HighScore> _scores = new();

    public IReadOnlyList<HighScore> Scores => _scores;

    public void AddScore(HighScore score)
    {
        if (score is null) throw new ArgumentNullException(nameof(score));
        _scores.Add(score);
    }

    /// <summary>Лучший счёт для указанного режима (0, если рекордов нет).</summary>
    public int GetBest(GameMode mode)
    {
        return _scores
            .Where(s => s.Mode == mode)
            .Select(s => s.Score)
            .DefaultIfEmpty(0)
            .Max();
    }

    public void Save(string path)
    {
        string? dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        string json = JsonSerializer.Serialize(_scores, JsonOptions);
        File.WriteAllText(path, json);
    }

    public void Load(string path)
    {
        // Частая ошибка из лабы 1: проверка File.Exists ОБЯЗАТЕЛЬНА
        if (!File.Exists(path))
        {
            _scores = new List<HighScore>();
            return;
        }

        try
        {
            string json = File.ReadAllText(path);
            _scores = JsonSerializer.Deserialize<List<HighScore>>(json, JsonOptions)
                      ?? new List<HighScore>();
        }
        catch (JsonException)
        {
            _scores = new List<HighScore>();
        }
    }
}