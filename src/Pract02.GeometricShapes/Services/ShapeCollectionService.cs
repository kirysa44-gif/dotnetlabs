using Pract02.GeometricShapes.Models;

namespace Pract02.GeometricShapes.Services;

/// <summary>
/// Сервіс управління поліморфною колекцією геометричних фігур.
/// </summary>
public sealed class ShapeCollectionService
{
    private readonly List<Shape> _shapes;

    public ShapeCollectionService()
    {
        // Попередньо заповнена поліморфна колекція похідних об'єктів
        _shapes =
        [
            new Circle("Коло основи", "Синій", 5.0),
            new Rectangle("Прямокутник панелі", "Зелений", 8.0, 4.5),
            new Triangle("Єгипетський трикутник", "Червоний", 3.0, 4.0, 5.0),
            new Circle("Малий диск", "Жовтий", 2.5),
            new Rectangle("Квадратний блок", "Фіолетовий", 6.0, 6.0)
        ];
    }

    public IReadOnlyList<Shape> GetAll() => _shapes;

    public void AddShape(Shape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        _shapes.Add(shape);
    }

    public (double TotalArea, double TotalPerimeter) CalculateTotals()
    {
        double totalArea = 0;
        double totalPerimeter = 0;

        foreach (Shape shape in _shapes)
        {
            totalArea += shape.CalculateArea();
            totalPerimeter += shape.CalculatePerimeter();
        }

        return (totalArea, totalPerimeter);
    }

    public List<Shape> GetSortedByArea(bool descending = false)
    {
        List<Shape> sorted = [.. _shapes];
        sorted.Sort(); // Використовує Shape.CompareTo(Shape?)

        if (descending)
        {
            sorted.Reverse();
        }

        return sorted;
    }
}