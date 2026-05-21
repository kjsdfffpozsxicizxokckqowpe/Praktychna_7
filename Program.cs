using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var group = DemoData.CreateGroup();

while (true)
{
    PrintMenu(group);
    var choice = Read("Ваш вибір: ");

    switch (choice)
    {
        case "38":
            DemoStructures(group);
            break;
        case "39":
            Console.WriteLine(PerformanceTest.Compare(50000));
            break;
        case "40":
            var record = group.Students[0].GetRecord();
            Console.WriteLine(record);
            break;
        case "41":
            Console.WriteLine(group.GetGradeHistoryReport());
            break;
        case "42":
            TestEquality();
            break;
        case "43":
            group.OptimizeStorage();
            Console.WriteLine("Оптимізацію виконано.");
            Console.WriteLine(string.Join(Environment.NewLine, group.GetAllRecords().Select(item => item.ToString())));
            break;
        case "44":
            DemoDateRange();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Пункти 1-37 належать попереднім практичним. У цій роботі активні пункти 38-44.");
            break;
    }

    Pause();
}

static void PrintMenu(StudentGroup group)
{
    Console.Clear();
    Console.WriteLine("Student Group Management System: структури");
    Console.WriteLine($"Група: {group.Name}, студентів: {group.Students.Count}");
    Console.WriteLine("1-37. Пункти попередніх практичних");
    Console.WriteLine("38. Продемонструвати роботу зі структурами");
    Console.WriteLine("39. Порівняти продуктивність struct vs class");
    Console.WriteLine("40. Перетворити студента у StudentRecord");
    Console.WriteLine("41. Показати історію оцінок через структури");
    Console.WriteLine("42. Тестування Equals та IEquatable<T>");
    Console.WriteLine("43. Оптимізація зберігання даних групи");
    Console.WriteLine("44. Варіант 1: DateRange");
    Console.WriteLine("0. Вийти");
}

static void DemoStructures(StudentGroup group)
{
    var point = new Point(2, 4);
    var grade = new GradeRecord("ООП", 9.5, DateTime.Today);
    var complex = new ComplexNumber(3, 4);
    Console.WriteLine(point);
    Console.WriteLine(grade);
    Console.WriteLine(group.Students[0].GetRecord());
    Console.WriteLine(complex);
    var (x, y) = point;
    Console.WriteLine($"Deconstruct Point: {x}, {y}");
}

static void TestEquality()
{
    var first = new Point(1, 2);
    var second = new Point(1, 2);
    var gradeA = new GradeRecord("ООП", 10, DateTime.Today);
    var gradeB = new GradeRecord("ООП", 10, DateTime.Today);
    Console.WriteLine($"Point Equals: {first.Equals(second)}");
    Console.WriteLine($"Point ==: {first == second}");
    Console.WriteLine($"GradeRecord Equals: {gradeA.Equals(gradeB)}");
    Console.WriteLine($"GradeRecord !=: {gradeA != gradeB}");
}

static void DemoDateRange()
{
    var first = new DateRange(new DateTime(2026, 5, 1), new DateTime(2026, 5, 10));
    var second = new DateRange(new DateTime(2026, 5, 5), new DateTime(2026, 5, 20));
    Console.WriteLine(first);
    Console.WriteLine(second);
    Console.WriteLine($"first < second: {first < second}");
    Console.WriteLine($"Перетин: {first.Overlaps(second)}");
}

static string Read(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Enter...");
    Console.ReadLine();
}

