using AttendanceMonitoringSystem.Web.Modules.Students.Data.Daos;

namespace AttendanceMonitoringSystem.Web.Modules.Students.Contracts;

public class StudentLookup : IStudentLookup
{
    private readonly StudentDao _studentDao;

    public StudentLookup(StudentDao studentDao)
    {
        _studentDao = studentDao;
    }

    public async Task<StudentSummary?> GetStudentSummaryAsync(string studentNumber)
    {
        var student = await _studentDao.GetStudentAsync(studentNumber);
        if (student is null)
        {
            return null;
        }

        return new StudentSummary(
            student.StudentNumber,
            student.FullName);
    }
} 