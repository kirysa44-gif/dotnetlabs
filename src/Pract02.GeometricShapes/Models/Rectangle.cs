using Pract02.GeometricShapes.Exceptions;

namespace Pract02.GeometricShapes.Models;

/// <summary>
/// Похідний клас: Прямокутник.
/// </summary>
public class Rectangle : Shape
{
    private double _width;
    private double _height;

    public double Width
    {
        get => _width;
        set
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
            {
                throw new InvalidShapeException(
                    $"Ширина прямокутника має бути додатною (передано: {value}).",
                    nameof(Rectangle));
            }

            _width = value;
        }
    }

    public double Height
    {
        get => _height;
        set
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
            {
                throw new InvalidShapeException(
                    $"Висота прямокутника має бути додатною (передано: {value}).",
                    nameof(Rectangle));
            }

            _height = value;
        }
    }

    public Rectangle(double width, double height)
        : this("Прямокутник", "Зелений", width, height)
    {
    }

    public Rectangle(string name, string color, double width, double height)
        : base(name, color)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea() => Width * Height;

    public override double CalculatePerimeter() => 2.0 * (Width + Height);

    public override string GetSummary()
    {
        return $"[Прямокутник] {base.GetSummary()} ({Width:F2} × {Height:F2})";
    }
}