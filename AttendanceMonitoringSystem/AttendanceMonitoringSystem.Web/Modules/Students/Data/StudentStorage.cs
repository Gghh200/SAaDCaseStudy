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
}
