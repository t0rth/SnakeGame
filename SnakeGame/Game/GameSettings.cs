namespace SnakeGame.Game;

/// <summary>
/// Настройки игры — только данные, отдельно от логики (принцип разделения данных и логики).
/// </summary>
public class GameSettings
{
    public int FieldWidth { get; set; } = 20;
    public int FieldHeight { get; set; } = 20;
    public int CellSize { get; set; } = 20;

    /// <summary>Базовый интервал тика в миллисекундах.</summary>
    public int BaseTickMs { get; set; } = 200;

    /// <summary>Минимальный интервал (максимальная скорость).</summary>
    public int MinTickMs { get; set; } = 60;

    /// <summary>Множитель интервала после каждого роста (меньше 1 — ускорение).</summary>
    public double SpeedUpFactor { get; set; } = 0.93;

    /// <summary>Количество препятствий в усложнённом режиме.</summary>
    public int ObstacleCount { get; set; } = 15;

    /// <summary>Стартовая длина змейки.</summary>
    public int InitialSnakeLength { get; set; } = 3;
}