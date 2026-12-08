namespace SnakeGame.Models;

/// <summary>
/// Класс данных одного рекорда (аналог CEnemyTemplate из лабы 1).
/// Только автосвойства — никакой логики, чтобы JSON-сериализация работала «из коробки».
/// </summary>
public class HighScore
{
    public string PlayerName { get; set; } = "Player";
    public int Score { get; set; }
    public GameMode Mode { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}