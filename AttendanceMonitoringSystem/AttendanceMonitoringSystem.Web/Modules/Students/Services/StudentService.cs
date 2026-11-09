using PgrStudentManagement.Web.Modules.Students.Contracts;
using PgrStudentManagement.Web.Modules.Students.Data;
using PgrStudentManagement.Web.Modules.Students.Models;
using PgrStudentManagement.Web.Modules.Attendance.Contracts;

namespace PgrStudentManagement.Web.Modules.Students.Services;

public class StudentService : IStudentLookup 
{
    private readonly StudentStorage _studentStorage;
    private readonly IMarkStudentAttendance _markStudentAttendance;

    public StudentService(StudentStorage studentStorage, IMarkStudentAttendance markStudentAttendance)
    {
        _studentStorage = studentStorage;
        _markStudentAttendance = markStudentAttendance;
    }

    public IReadOnlyList<Student> GetStudents()
    {
        return _studentStorage
            .GetStudents()
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .ThenBy(student => student.StudentNumber)
            .ToList();
    }

    public Student? GetStudent(string studentNumber)
    {
        return _studentStorage.GetStudent(studentNumber);
    }

    public StudentSummary? GetStudentSummary(string studentNumber)
    {
        var student = _studentStorage.GetStudent(studentNumber);
        if (student is null)
        {
            return null;
        }

        return new StudentSummary(
            student.StudentNumber,
            student.FullName);
    }

    public MarkStudentAttendance? MarkStudentAttendance(string studentNumber, string code)
    {
        return _markStudentAttendance.LogStudentAttendanceStudent(studentNumber, code);
    }
}
