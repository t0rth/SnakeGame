using SnakeGame.Models;

namespace SnakeGame.Game;

/// <summary>Интерфейс для всего, что умеет двигаться по полю.</summary>
public interface IMovable
{
    Direction Direction { get; }
    void SetDirection(Direction direction);
    void Move(bool grow);
}