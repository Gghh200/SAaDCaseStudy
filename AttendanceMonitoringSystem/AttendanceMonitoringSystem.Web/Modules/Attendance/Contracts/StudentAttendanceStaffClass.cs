using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;
using PgrStudentManagement.Web.Modules.Sessions.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public class StudentAttendanceStaffClass : IStudentAttendanceStaff
{
    private readonly SessionDao _sessionDao;

    public StudentAttendanceStaffClass(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

    public async Task LogStudentAttendanceStaffAsync(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        await _sessionDao.StudentAttendanceStaffAsync(studentNumber, sessionId, staffNumber, attendance);
    }
}