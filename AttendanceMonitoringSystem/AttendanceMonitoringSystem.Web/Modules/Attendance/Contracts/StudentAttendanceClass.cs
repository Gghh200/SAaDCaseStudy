using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public class StudentAttendanceClass : IStudentAttendance
{
    private readonly SessionDao _sessionDao;
    
    public StudentAttendanceClass(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

    public async Task StudentAttendanceStudentAsync(string studentNumber, string code)
    {
        await _sessionDao.StudentAttendanceStudentAsync(studentNumber, code);
    }
}