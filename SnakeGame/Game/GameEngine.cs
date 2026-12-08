using System.Windows;
using SnakeGame.Models;

namespace SnakeGame.Game;

/// <summary>
/// Игровой движок — вся игровая логика.
/// Публикует события (издатель): ScoreChanged, GameOver, FoodEaten, DirectionChanged.
/// UI подписывается и обновляется — движок не знает про UI (слабая связанность).
/// </summary>
public class GameEngine
{
    private readonly GameSettings _settings;
    private readonly GameField _field;
    private readonly Snake _snake;
    private readonly GameMode _mode;

    // === Свои события (критерий «Отлично») ===
    public event Action<int>? ScoreChanged;        // новый счёт
    public event Action? GameOver;                 // игра окончена
    public event Action? FoodEaten;                // еда съедена (для звука/анимации)
    public event Action<Direction>? DirectionChanged; // направление изменилось

    public Food Food { get; private set; }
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
            _field.GenerateObstacles(settings.ObstacleCount, _snake.Segments);

        Food = SpawnFood();
    }

    public void SetDirection(Direction dir)
    {
        _snake.SetDirection(dir);
        if (_snake.Direction == dir)
            DirectionChanged?.Invoke(dir);
    }

    public void Step()
    {
        if (IsGameOver) return;

        Point nextHead = GetNextHead();
        bool willEat = nextHead == Food.Position;

        // Коллизии границы и препятствий — через полиморфизм (IsBlocking)
        if (!_field.IsInside(nextHead) || _field.IsObstacle(nextHead))
        {
            EndGame();
            return;
        }

        // Коллизия с телом: если не едим — хвост сдвинется, проверяем без последнего сегмента.
        bool hitsBody = willEat
            ? _snake.Segments.Contains(nextHead)
            : _snake.Segments.Take(_snake.Length - 1).Contains(nextHead);

        if (hitsBody)
        {
            EndGame();
            return;
        }

        _snake.Move(grow: willEat);

        if (willEat)
        {
            Food = SpawnFood();
            ScoreChanged?.Invoke(Score);
            FoodEaten?.Invoke();
            CurrentTickMs = Math.Max(
                _settings.MinTickMs,
                (int)(CurrentTickMs * _settings.SpeedUpFactor));
        }
    }

    private void EndGame()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        GameOver?.Invoke();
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

    private Food SpawnFood()
    {
        var forbidden = new HashSet<Point>(_snake.Segments);
        foreach (var o in _field.Obstacles)
            forbidden.Add(o.Position);

        int totalCells = _field.Width * _field.Height;
        if (forbidden.Count >= totalCells)
            return new Food(new Point(0, 0)); // победный «угол»

        var rnd = new Random();
        Point candidate;
        int attempts = 0;
        do
        {
            candidate = new Point(rnd.Next(_field.Width), rnd.Next(_field.Height));
        } while (forbidden.Contains(candidate) && ++attempts < 10_000);

        return new Food(candidate);
    }
}