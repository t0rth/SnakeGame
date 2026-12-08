using SnakeGame.Models;

namespace SnakeGame.Storage;

/// <summary>
/// Интерфейс хранилища рекордов. Позволяет подменить JSON на XML/БД/облако
/// без изменения клиентского кода (принцип DIP).
/// </summary>
public interface IScoreStorage
{
    IReadOnlyList<HighScore> Scores { get; }
    void AddScore(HighScore score);
    int GetBest(GameMode mode);
    void Save(string path);
    void Load(string path);
}