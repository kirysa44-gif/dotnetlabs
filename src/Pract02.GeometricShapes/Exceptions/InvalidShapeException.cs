namespace Pract02.GeometricShapes.Exceptions;

/// <summary>
/// Власний клас винятку для помилок побудови та валідації геометричних фігур.
/// </summary>
public class InvalidShapeException : Exception
{
    public string? ShapeType { get; }

    public InvalidShapeException()
    {
    }

    public InvalidShapeException(string message)
        : base(message)
    {
    }

    public InvalidShapeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public InvalidShapeException(string message, string shapeType)
        : base(message)
    {
        ShapeType = shapeType;
    }
}