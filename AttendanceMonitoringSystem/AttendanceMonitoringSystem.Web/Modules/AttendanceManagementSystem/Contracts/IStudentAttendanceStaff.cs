using AttendanceMonitoringSystem.Web.Modules.Sessions.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public interface IStudentAttendanceStaff
{
    Task LogStudentAttendanceStaffAsync(string studentNumber, string sessionId, string staffNumber, Attended attendance);
}
