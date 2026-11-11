using PgrStudentManagement.Web.Modules.Sessions.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IStudentAttendanceStaff
{
    void LogStudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance);
}
