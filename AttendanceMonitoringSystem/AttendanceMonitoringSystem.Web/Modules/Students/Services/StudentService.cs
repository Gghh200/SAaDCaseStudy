using PgrStudentManagement.Web.Modules.Students.Contracts;
using PgrStudentManagement.Web.Modules.Students.Data;
using PgrStudentManagement.Web.Modules.Students.Models;
using PgrStudentManagement.Web.Modules.Attendance.Contracts;
using PgrStudentManagement.Web.Modules.Students.Data.Daos;

namespace PgrStudentManagement.Web.Modules.Students.Services;

public class StudentService 
{
    private readonly StudentStorage _studentStorage;
    private readonly IStudentAttendance _studentAttendance;
    private readonly StudentDao _studentDao;

    public StudentService(StudentStorage studentStorage, IStudentAttendance studentAttendance, StudentDao studentDao)
    {
        _studentStorage = studentStorage;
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

    public void StudentAttendance(string studentNumber, string code)
    {
        _studentAttendance.LogStudentAttendanceStudent(studentNumber, code);
    }
}
