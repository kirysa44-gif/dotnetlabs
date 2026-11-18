using System.Text;
using Pract02.GeometricShapes.Exceptions;
using Pract02.GeometricShapes.Models;
using Pract02.GeometricShapes.Services;
using Pract02.GeometricShapes.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

ShapeCollectionService shapeService = new();
bool isRunning = true;

while (isRunning)
{
    ConsoleHelper.PrintHeader("ГЕОМЕТРИЧНІ ФІГУРИ — ООП ТА ВИНЯТКИ (.NET 10)");
    Console.WriteLine("1. Вивести всі фігури (поліморфний foreach)");
    Console.WriteLine("2. Додати нову фігуру до колекції");
    Console.WriteLine("3. Відсортувати фігури за площею (IComparable<Shape>)");
    Console.WriteLine("4. Підрахувати сумарну площу та периметр усіх фігур");
    Console.WriteLine("5. Демонстрація власного винятку InvalidShapeException");
    Console.WriteLine("0. Вихід");
    Console.WriteLine(new string('-', 60));

    int choice = ConsoleHelper.ReadIntInRange("Оберіть пункт меню: ", 0, 5);

    Action action = choice switch
    {
        1 => () => DisplayShapes(shapeService.GetAll(), "СПИСОК ГЕОМЕТРИЧНИХ ФІГУР"),
        2 => () => AddNewShapeInteractive(shapeService),
        3 => () => DisplaySortedShapes(shapeService),
        4 => () => DisplayTotals(shapeService),
        5 => RunExceptionHandlingDemo,
        0 => () =>
        {
            ConsoleHelper.PrintSuccess("\nРоботу програми завершено. До побачення!");
            isRunning = false;
        },
        _ => () => ConsoleHelper.PrintError("Невідомий пункт меню.")
    };

    action.Invoke();
}

static void DisplayShapes(IReadOnlyList<Shape> shapes, string title)
{
    ConsoleHelper.PrintHeader(title);

    if (shapes.Count == 0)
    {
        ConsoleHelper.PrintWarning("Колекція фігур порожня.");
        return;
    }

    int index = 1;
    foreach (Shape shape in shapes)
    {
        Console.WriteLine($"{index,2}. {shape.GetSummary()}");
        index++;
    }
}

static void AddNewShapeInteractive(ShapeCollectionService service)
{
    Console.WriteLine("\nОберіть тип фігури:");
    Console.WriteLine("  1. Коло");
    Console.WriteLine("  2. Прямокутник");
    Console.WriteLine("  3. Трикутник");

    int typeChoice = ConsoleHelper.ReadIntInRange("Тип (1-3): ", 1, 3);
    string name = ConsoleHelper.ReadRawString("Введіть назву фігури: ");
    string color = ConsoleHelper.ReadRawString("Введіть колір фігури: ");

    bool added = false;

    try
    {
        Shape newShape = typeChoice switch
        {
            1 => CreateCircle(name, color),
            2 => CreateRectangle(name, color),
            3 => CreateTriangle(name, color),
            _ => throw new InvalidOperationException("Невідомий тип фігури.")
        };

        service.AddShape(newShape);
        added = true;
        ConsoleHelper.PrintSuccess($"\nФігуру успішно додано:\n  {newShape.GetSummary()}");
    }
    catch (InvalidShapeException ex)
    {
        string typeInfo = string.IsNullOrEmpty(ex.ShapeType) ? string.Empty : $" [{ex.ShapeType}]";
        ConsoleHelper.PrintError($"Помилка параметрів фігури{typeInfo}: {ex.Message}");
    }
    catch (Exception ex)
    {
        ConsoleHelper.PrintError($"Непередбачена помилка: {ex.Message}");
    }
    finally
    {
        if (!added)
        {
            ConsoleHelper.PrintWarning("Додавання скасовано. Колекція залишилася без змін.");
        }
    }
}

static Circle CreateCircle(string name, string color)
{
    double radius = ConsoleHelper.ReadDouble("Введіть радіус кола: ");
    return new Circle(name, color, radius);
}

static Rectangle CreateRectangle(string name, string color)
{
    double width = ConsoleHelper.ReadDouble("Введіть ширину прямокутника: ");
    double height = ConsoleHelper.ReadDouble("Введіть висоту прямокутника: ");
    return new Rectangle(name, color, width, height);
}

static Triangle CreateTriangle(string name, string color)
{
    double a = ConsoleHelper.ReadDouble("Введіть сторону A: ");
    double b = ConsoleHelper.ReadDouble("Введіть сторону B: ");
    double c = ConsoleHelper.ReadDouble("Введіть сторону C: ");
    return new Triangle(name, color, a, b, c);
}

static void DisplaySortedShapes(ShapeCollectionService service)
{
    Console.WriteLine("\nОберіть напрямок сортування за площею:");
    Console.WriteLine("  1. За зростанням");
    Console.WriteLine("  2. За спаданням");

    int dir = ConsoleHelper.ReadIntInRange("Ваш вибір (1-2): ", 1, 2);
    List<Shape> sorted = service.GetSortedByArea(descending: dir == 2);

    DisplayShapes(sorted, "ФІГУРИ, ВІДСОРТОВАНІ ЗА ПЛОЩЕЮ");
}

static void DisplayTotals(ShapeCollectionService service)
{
    ConsoleHelper.PrintHeader("СУМАРНІ ПОКАЗНИКИ КОЛЕКЦІЇ ФІГУР");
    IReadOnlyList<Shape> shapes = service.GetAll();

    if (shapes.Count == 0)
    {
        ConsoleHelper.PrintWarning("У колекції немає фігур.");
        return;
    }

    var (totalArea, totalPerimeter) = service.CalculateTotals();
    Console.WriteLine($"Кількість фігур   : {shapes.Count}");
    Console.WriteLine($"Сумарна площа     : {totalArea:F2}");
    Console.WriteLine($"Сумарний периметр : {totalPerimeter:F2}");
}

static void RunExceptionHandlingDemo()
{
    ConsoleHelper.PrintHeader("ДЕМОНСТРАЦІЯ ВИНЯТКУ InvalidShapeException");

    Action[] invalidCases =
    [
        () => _ = new Circle("Порожнє коло", "Синій", -4.0),
        () => _ = new Rectangle("", "Зелений", 5.0, 10.0),
        () => _ = new Triangle("Неможливий трикутник", "Червоний", 1.0, 2.0, 10.0),
        () => _ = new Triangle("Нульова сторона", "Білий", 0.0, 4.0, 5.0)
    ];

    for (int i = 0; i < invalidCases.Length; i++)
    {
        try
        {
            Console.WriteLine($"\nТест #{i + 1}: спроба створити некоректну фігуру...");
            invalidCases[i].Invoke();
        }
        catch (InvalidShapeException ex)
        {
            ConsoleHelper.PrintError($"Перехоплено InvalidShapeException [{ex.ShapeType}]: {ex.Message}");
        }
        finally
        {
            Console.WriteLine($"Блок finally для тесту #{i + 1} виконано.");
        }
    }
}