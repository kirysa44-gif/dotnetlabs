using Pract02.GeometricShapes.Exceptions;

namespace Pract02.GeometricShapes.Models;

/// <summary>
/// Похідний клас: Трикутник (перевірка нерівності трикутника та формула Герона).
/// </summary>
public class Triangle : Shape
{
    public double SideA { get; }
    public double SideB { get; }
    public double SideC { get; }

    public Triangle(double sideA, double sideB, double sideC)
        : this("Трикутник", "Червоний", sideA, sideB, sideC)
    {
    }

    public Triangle(string name, string color, double sideA, double sideB, double sideC)
        : base(name, color)
    {
        ValidateSide(sideA, nameof(sideA));
        ValidateSide(sideB, nameof(sideB));
        ValidateSide(sideC, nameof(sideC));

        if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
        {
            throw new InvalidShapeException(
                $"Порушено нерівність трикутника для сторін ({sideA}; {sideB}; {sideC}): сума будь-яких двох сторін має бути більшою за третю.",
                nameof(Triangle));
        }

        SideA = sideA;
        SideB = sideB;
        SideC = sideC;
    }

    private static void ValidateSide(double value, string paramName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
        {
            throw new InvalidShapeException(
                $"Сторона трикутника ({paramName}) має бути додатною (передано: {value}).",
                nameof(Triangle));
        }
    }

    public override double CalculatePerimeter() => SideA + SideB + SideC;

    public override double CalculateArea()
    {
        double semiPerimeter = CalculatePerimeter() / 2.0;
        return Math.Sqrt(
            semiPerimeter *
            (semiPerimeter - SideA) *
            (semiPerimeter - SideB) *
            (semiPerimeter - SideC));
    }

    public override string GetSummary()
    {
        return $"[Трикутник] {base.GetSummary()} (сторони: {SideA:F2}; {SideB:F2}; {SideC:F2})";
    }
}