using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public class StudentAttendanceClass : IStudentAttendance
{
    private readonly SessionDao _sessionDao;
    
    public StudentAttendanceClass(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

    public async Task<bool> StudentAttendanceStudentAsync(string studentNumber, string code)
    {
        return await _sessionDao.StudentAttendanceStudentAsync(studentNumber, code);
    }
}