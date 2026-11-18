using Pract02.GeometricShapes.Exceptions;

namespace Pract02.GeometricShapes.Models;

/// <summary>
/// Похідний клас: Коло.
/// </summary>
public class Circle : Shape
{
    private double _radius;

    public double Radius
    {
        get => _radius;
        set
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
            {
                throw new InvalidShapeException(
                    $"Радіус кола має бути додатним скінченним числом (передано: {value}).",
                    nameof(Circle));
            }

            _radius = value;
        }
    }

    public Circle(double radius)
        : this("Коло", "Синій", radius)
    {
    }

    public Circle(string name, string color, double radius)
        : base(name, color)
    {
        Radius = radius;
    }

    public override double CalculateArea() => Math.PI * Radius * Radius;

    public override double CalculatePerimeter() => 2.0 * Math.PI * Radius;

    public override string GetSummary()
    {
        return $"[Коло] {base.GetSummary()} (R = {Radius:F2})";
    }
}