using System.Windows;
using SnakeGame.Models;

namespace SnakeGame.Game;

/// <summary>
/// Игровое поле: размеры, границы, препятствия.
/// Список препятствий инкапсулирован — снаружи доступен только для чтения.
/// Препятствия хранятся как наследники GameObject — единообразная обработка.
/// </summary>
public class GameField
{
    private readonly List<Obstacle> _obstacles = new();

    public int Width { get; }
    public int Height { get; }
    public IReadOnlyList<Obstacle> Obstacles => _obstacles;

    /// <summary>Позиции препятствий — удобно для HashSet-проверок.</summary>
    public IEnumerable<Point> ObstaclePositions => _obstacles.Select(o => o.Position);

    public GameField(int width, int height)
    {
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
        Width = width;
        Height = height;
    }

    public bool IsInside(Point p) =>
        p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;

    public bool IsObstacle(Point p) => _obstacles.Any(o => o.Position == p);

    /// <summary>
    /// Генерация препятствий. forbidden — клетки, которые нельзя занимать
    /// (тело змейки, еда, стартовая голова).
    /// </summary>
    public void GenerateObstacles(int count, IEnumerable<Point> forbidden)
    {
        _obstacles.Clear();
        if (count <= 0) return;

        var forbiddenSet = new HashSet<Point>(forbidden);
        var rnd = new Random();
        int attempts = 0;
        int maxAttempts = Math.Max(count * 100, 1000);

        while (_obstacles.Count < count && attempts < maxAttempts)
        {
            var p = new Point(rnd.Next(Width), rnd.Next(Height));
            if (!forbiddenSet.Contains(p) && !_obstacles.Any(o => o.Position == p))
                _obstacles.Add(new Obstacle(p));
            attempts++;
        }
    }
}