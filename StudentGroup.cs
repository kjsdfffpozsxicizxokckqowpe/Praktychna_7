using System.Diagnostics;
using System.Text;

sealed class StudentGroup
{
    private StudentRecord[] _records = [];

    public StudentGroup(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public List<Student> Students { get; } = [];
    public Point[] LabPlaces { get; set; } = [];

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public void OptimizeStorage()
    {
        _records = GetAllRecords();
    }

    public StudentRecord[] GetAllRecords()
    {
        return _records.Length > 0 ? _records : Students.Select(student => student.GetRecord()).ToArray();
    }

    public GradeRecord[] GetGradeHistory()
    {
        return Students.SelectMany(student => student.GradeHistory).ToArray();
    }

    public string GetGradeHistoryReport()
    {
        var builder = new StringBuilder();
        foreach (var record in GetGradeHistory())
        {
            builder.AppendLine(record.ToString());
        }

        builder.AppendLine("Лабораторні місця:");
        foreach (var point in LabPlaces)
        {
            builder.AppendLine(point.ToString());
        }

        return builder.ToString();
    }
}

