namespace StudentManagementSystem.Models;

public class Student : Person
{
    private readonly List<double> _marks = new();

    public string StudentId { get; private set; }

    public IReadOnlyList<double> Marks => _marks.AsReadOnly();

    public Student(string studentId, string name, string email)
        : base(name, email)
    {
        StudentId = studentId;
    }

    public void AddMark(double mark)
    {
        if (mark < 0 || mark > 100)
        {
            throw new ArgumentException(
                "Marks must be between 0 and 100.");
        }

        _marks.Add(mark);
    }

    public double CalculateAverage()
    {
        return _marks.Count == 0 ? 0 : _marks.Average();
    }

    public override string GetDetails()
    {
        return base.GetDetails() +
               $"\nStudent ID: {StudentId}" +
               $"\nAverage Marks: {CalculateAverage():F2}";
    }
}