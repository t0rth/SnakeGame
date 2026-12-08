using System.Windows;
using SnakeGame.Models;

namespace SnakeGame.Game;

/// <summary>
/// Игровой движок — вся игровая логика: тик, движение, коллизии, скорость, еда.
/// </summary>
public class GameEngine
{
    private readonly GameSettings _settings;
    private readonly GameField _field;
    private readonly Snake _snake;
    private readonly GameMode _mode;

    public Point Food { get; private set; }
    public int Score => _snake.Length - _settings.InitialSnakeLength;
    public bool IsGameOver { get; private set; }
    public Snake Snake => _snake;
    public GameField Field => _field;
    public GameMode Mode => _mode;
    public int CurrentTickMs { get; private set; }

    public GameEngine(GameSettings settings, GameMode mode)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _mode = mode;

        _field = new GameField(settings.FieldWidth, settings.FieldHeight);
        _snake = new Snake(
            new Point(settings.FieldWidth / 2, settings.FieldHeight / 2),
            settings.InitialSnakeLength);

        CurrentTickMs = settings.BaseTickMs;

        if (mode == GameMode.Hard)
        {
            // Запрещаем ставить препятствия на змейку
            _field.GenerateObstacles(settings.ObstacleCount, _snake.Segments);
        }

        SpawnFood();
    }

    public void SetDirection(Direction dir) => _snake.SetDirection(dir);

    public void Step()
    {
        if (IsGameOver) return;

        Point nextHead = GetNextHead();

        // Едим ли на этом шаге?
        bool willEat = nextHead == Food;

        // Коллизии границы и препятствий
        if (!_field.IsInside(nextHead) || _field.IsObstacle(nextHead))
        {
            IsGameOver = true;
            return;
        }

        // Коллизия с телом: если не едим — хвост сдвинется, поэтому проверяем
        // занятость клетки среди всех сегментов кроме последнего (он уйдёт).
        // Если едим — хвост остаётся, проверяем все сегменты.
        bool hitsBody = willEat
            ? _snake.Segments.Contains(nextHead)
            : _snake.Segments.Take(_snake.Length - 1).Contains(nextHead);

        if (hitsBody)
        {
            IsGameOver = true;
            return;
        }

        _snake.Move(grow: willEat);

        if (willEat)
        {
            SpawnFood();
            // Скорость растёт с длиной
            CurrentTickMs = Math.Max(
                _settings.MinTickMs,
                (int)(CurrentTickMs * _settings.SpeedUpFactor));
        }
    }

    private Point GetNextHead()
    {
        Point h = _snake.Head;
        return _snake.Direction switch
        {
            Direction.Up => new Point(h.X, h.Y - 1),
            Direction.Down => new Point(h.X, h.Y + 1),
            Direction.Left => new Point(h.X - 1, h.Y),
            Direction.Right => new Point(h.X + 1, h.Y),
            _ => h
        };
    }

    private void SpawnFood()
    {
        var forbidden = new HashSet<Point>(_snake.Segments);
        foreach (var o in _field.Obstacles)
            forbidden.Add(o);

        // Если свободных клеток нет — победа, ставим еду в угол (игра продолжится)
        int totalCells = _field.Width * _field.Height;
        if (forbidden.Count >= totalCells)
        {
            Food = new Point(0, 0);
            return;
        }

        var rnd = new Random();
        Point candidate;
        int attempts = 0;
        do
        {
            candidate = new Point(rnd.Next(_field.Width), rnd.Next(_field.Height));
        } while (forbidden.Contains(candidate) && ++attempts < 10_000);

        Food = candidate;
    }
}