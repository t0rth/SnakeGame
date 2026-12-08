using System.Windows;
using System.Windows.Media;

namespace SnakeGame.Game;

/// <summary>Препятствие — наследник GameObject. Блокирует клетку.</summary>
public class Obstacle : GameObject
{
    public Obstacle(Point position) : base(position) { }

    public override Brush Color => Brushes.DimGray;
    public override bool IsEllipse => false;

    /// <summary>Переопределение виртуального свойства: препятствие блокирует клетку.</summary>
    public override bool IsBlocking => true;
}