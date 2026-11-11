using PgrStudentManagement.Web.Modules.Attendance.Data;
using PgrStudentManagement.Web.Modules.Sessions.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public class StudentAttendanceStaffClass : IStudentAttendanceStaff
{
    private readonly SessionsStorage _sessionsStorage;

    public StudentAttendanceStaffClass(SessionsStorage sessionsStorage)
    {
        _sessionsStorage = sessionsStorage;
    }

    public void LogStudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        _sessionsStorage.StudentAttendanceStaff(studentNumber, sessionId, staffNumber, attendance);
    }
}