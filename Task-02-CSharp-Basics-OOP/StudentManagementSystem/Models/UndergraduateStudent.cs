namespace StudentManagementSystem.Models;

public class UndergraduateStudent : Student
{
    public string DegreeProgram { get; private set; }

    public UndergraduateStudent(
        string studentId,
        string name,
        string email,
        string degreeProgram)
        : base(studentId, name, email)
    {
        DegreeProgram = degreeProgram;
    }

    public override string GetDetails()
    {
        return base.GetDetails() +
               $"\nDegree Program: {DegreeProgram}";
    }
}