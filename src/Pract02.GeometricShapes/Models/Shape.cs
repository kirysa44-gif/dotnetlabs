using Pract02.GeometricShapes.Exceptions;

namespace Pract02.GeometricShapes.Models;

/// <summary>
/// Абстрактний базовий клас геометричної фігури з інкапсуляцією та підтримкою порівняння за площею.
/// </summary>
public abstract class Shape : IComparable<Shape>
{
    private string _name = string.Empty;
    private string _color = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidShapeException("Назва фігури не може бути порожньою.", GetType().Name);
            }

            _name = value.Trim();
        }
    }

    public string Color
    {
        get => _color;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidShapeException("Колір фігури не може бути порожнім.", GetType().Name);
            }

            _color = value.Trim();
        }
    }

    protected Shape(string name)
        : this(name, "Без кольору")
    {
    }

    protected Shape(string name, string color)
    {
        Name = name;
        Color = color;
    }

    public abstract double CalculateArea();

    public abstract double CalculatePerimeter();

    public virtual string GetSummary()
    {
        return $"{Name} (колір: {Color}) | Площа: {CalculateArea():F2} | Периметр: {CalculatePerimeter():F2}";
    }

    public int CompareTo(Shape? other)
    {
        if (other is null)
        {
            return 1;
        }

        return CalculateArea().CompareTo(other.CalculateArea());
    }

    public override string ToString() => GetSummary();
}