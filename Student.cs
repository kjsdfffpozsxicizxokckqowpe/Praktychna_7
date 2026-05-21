using System.Diagnostics;
using System.Text;

sealed class Student
{
    public Student(string fullName, string recordBookNumber, double averageGrade)
    {
        FullName = fullName;
        RecordBookNumber = recordBookNumber;
        AverageGrade = Math.Clamp(Math.Round(averageGrade, 2), 0, 10);
    }

    public string FullName { get; }
    public string RecordBookNumber { get; }
    public double AverageGrade { get; }
    public List<GradeRecord> GradeHistory { get; } = [];

    public StudentRecord GetRecord()
    {
        return new StudentRecord(FullName, RecordBookNumber, AverageGrade);
    }
}

