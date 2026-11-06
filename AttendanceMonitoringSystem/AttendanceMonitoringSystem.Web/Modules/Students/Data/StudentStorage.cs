using PgrStudentManagement.Web.Modules.Students.Models;

namespace PgrStudentManagement.Web.Modules.Students.Data;

public class StudentStorage
{
    private readonly List<Student> _students =
    [
        new Student
        {
            StudentNumber = "S100001",
            FirstName = "John",
            LastName = "Doe",
        },
        new Student
        {
            StudentNumber = "S100002",
            FirstName = "Jane",
            LastName = "Smith",
        }
    ];

    private readonly List<StudentAssignment> _StudentAssignment =
    [
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100001",
        },
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100002",
        }
    ];

    public IReadOnlyList<Student> GetStudents()
    {
        return _students.AsReadOnly();
    }

    public Student? GetStudent(string studentNumber)
    {
        return _students.FirstOrDefault(
            student => student.StudentNumber == studentNumber);
    }

    public bool StudentNumberExists(string studentNumber)
    {
        return _students.Any(
            student => student.StudentNumber == studentNumber);
    }

    public IReadOnlyList<StudentAssignment> GetAssignmentsForStudent(string studentNumber)
    {
        return _StudentAssignment
            .Where(a => string.Equals(a.StudentNumber, studentNumber, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }
}
