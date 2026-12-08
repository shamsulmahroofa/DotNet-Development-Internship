using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services;

public class StudentService
{
    private readonly List<Student> _students = new();

    public bool RegisterStudent(
        string id,
        string name,
        string email,
        string degree)
    {
        if (_students.Any(s =>
            s.StudentId.Equals(
                id, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        Student student = new UndergraduateStudent(
            id, name, email, degree);

        _students.Add(student);

        return true;
    }

    public IReadOnlyList<Student> GetAllStudents()
    {
        return _students.AsReadOnly();
    }

    public Student? FindStudent(string id)
    {
        return _students.FirstOrDefault(s =>
            s.StudentId.Equals(
                id, StringComparison.OrdinalIgnoreCase));
    }

    public bool AddStudentMark(string id, double mark)
    {
        Student? student = FindStudent(id);

        if (student == null)
            return false;

        student.AddMark(mark);

        return true;
    }
}