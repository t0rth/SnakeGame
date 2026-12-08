using System.Windows;
using System.Windows.Media;
using SnakeGame.Models;

namespace SnakeGame.Game;

/// <summary>
/// Змейка. Наследник GameObject (полиморфизм — своя отрисовка головы),
/// реализует IMovable (интерфейс движения).
/// Инкапсуляция: список сегментов приватный, снаружи — только чтение.
/// </summary>
public class Snake : GameObject, IMovable
{
    private readonly List<Point> _segments;
    private Direction _direction;

    public IReadOnlyList<Point> Segments => _segments;
    public Point Head => _segments[0];
    public int Length => _segments.Count;
    public Direction Direction => _direction;

    // Полиморфизм: змейка рисуется зелёным, не эллипсом.
    public override Brush Color => Brushes.Green;
    public override bool IsEllipse => false;

    public Snake(Point start, int initialLength = 3) : base(start)
    {
        if (initialLength < 1)
            throw new ArgumentOutOfRangeException(nameof(initialLength));

        _segments = new List<Point>(initialLength);
        // Голова в start, хвост уходит влево
        for (int i = 0; i < initialLength; i++)
            _segments.Add(new Point(start.X - i, start.Y));
        _direction = Direction.Right;
    }

    /// <summary>Смена направления с защитой от разворота на 180°.</summary>
    public void SetDirection(Direction dir)
    {
        if ((_direction == Direction.Up && dir == Direction.Down) ||
            (_direction == Direction.Down && dir == Direction.Up) ||
            (_direction == Direction.Left && dir == Direction.Right) ||
            (_direction == Direction.Right && dir == Direction.Left))
            return;
        _direction = dir;
    }

    /// <summary>Движение: добавляем новую голову, убираем хвост, если не растём.</summary>
    public void Move(bool grow = false)
    {
        Point newHead = Head;
        switch (_direction)
        {
            case Direction.Up: newHead.Y -= 1; break;
            case Direction.Down: newHead.Y += 1; break;
            case Direction.Left: newHead.X -= 1; break;
            case Direction.Right: newHead.X += 1; break;
        }

        _segments.Insert(0, newHead);
        if (!grow)
            _segments.RemoveAt(_segments.Count - 1);

        // Обновляем унаследованную Position — теперь она указывает на голову.
        Position = newHead;
    }

    /// <summary>Проверка столкновения головы с телом.</summary>
    public bool IsSelfCollision()
    {
        Point head = Head;
        for (int i = 1; i < _segments.Count; i++)
            if (_segments[i] == head)
                return true;
        return false;
    }
}