using AttendanceMonitoringSystem.Web.Modules.Students.Models;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;
using AttendanceMonitoringSystem.Web.Modules.Students.Data.Daos;

namespace AttendanceMonitoringSystem.Web.Modules.Students.Services;

public class StudentService 
{
    private readonly IStudentAttendance _studentAttendance;
    private readonly StudentDao _studentDao;

    public StudentService(IStudentAttendance studentAttendance, StudentDao studentDao)
    {
        _studentAttendance = studentAttendance;
        _studentDao = studentDao;
    }

    public async Task<IReadOnlyList<Student>> GetStudentsAsync(CancellationToken cancellationToken = default)
    {
        var students = await _studentDao.GetStudentsAsync(cancellationToken);

        return students
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .ThenBy(student => student.StudentNumber)
            .ToList();
    }

    public Task<Student?> GetStudentAsync(
        string studentNumber,
        CancellationToken cancellationToken = default)
    {
        return _studentDao.GetStudentAsync(
            studentNumber,
            cancellationToken);
    }

    public async Task<bool> StudentAttendance(string studentNumber, string code)
    {
        return await _studentAttendance.StudentAttendanceStudentAsync(studentNumber, code);
    }

    public async Task<bool> Login(string studentNumber, string password)
    {
        return await _studentDao.Login(studentNumber, password);
    }
}
