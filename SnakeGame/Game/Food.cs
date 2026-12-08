using System.Windows;
using System.Windows.Media;

namespace SnakeGame.Game;

/// <summary>Еда — наследник GameObject. Полиморфизм: свой цвет и форма.</summary>
public class Food : GameObject
{
    public Food(Point position) : base(position) { }

    public override Brush Color => Brushes.OrangeRed;
    public override bool IsEllipse => true;
}