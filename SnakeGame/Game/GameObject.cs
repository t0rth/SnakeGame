using System.Windows;
using System.Windows.Media;

namespace SnakeGame.Game;

/// <summary>
/// Абстрактный базовый класс для всех объектов на поле.
/// Демонстрирует абстракцию и полиморфизм: каждый наследник
/// сам решает, как его рисовать и блокирует ли он клетку.
/// </summary>
public abstract class GameObject
{
    public Point Position { get; protected set; }

    protected GameObject(Point position)
    {
        Position = position;
    }

    /// <summary>Цвет отрисовки — переопределяется наследниками.</summary>
    public abstract Brush Color { get; }

    /// <summary>Форма отрисовки — переопределяется наследниками.</summary>
    public abstract bool IsEllipse { get; }

    /// <summary>Можно ли наступать на эту клетку (по умолчанию — да).</summary>
    public virtual bool IsBlocking => false;

    public override string ToString() => $"{GetType().Name} at ({Position.X},{Position.Y})";
}