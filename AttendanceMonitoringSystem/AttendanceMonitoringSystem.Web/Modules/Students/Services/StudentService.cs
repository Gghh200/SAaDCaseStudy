using PgrStudentManagement.Web.Modules.Students.Contracts;
using PgrStudentManagement.Web.Modules.Students.Data;
using PgrStudentManagement.Web.Modules.Students.Models;
using PgrStudentManagement.Web.Modules.Attendance.Contracts;

namespace PgrStudentManagement.Web.Modules.Students.Services;

public class StudentService 
{
    private readonly StudentStorage _studentStorage;
    private readonly IStudentAttendance _studentAttendance;

    public StudentService(StudentStorage studentStorage, IStudentAttendance studentAttendance)
    {
        _studentStorage = studentStorage;
        _studentAttendance = studentAttendance;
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

    public StudentAttendance? StudentAttendance(string studentNumber, string code)
    {
        return _studentAttendance.LogStudentAttendanceStudent(studentNumber, code);
    }
}
