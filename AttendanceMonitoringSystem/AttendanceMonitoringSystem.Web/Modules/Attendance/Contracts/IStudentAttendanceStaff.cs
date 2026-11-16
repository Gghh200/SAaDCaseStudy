using PgrStudentManagement.Web.Modules.Sessions.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IStudentAttendanceStaff
{
    Task LogStudentAttendanceStaffAsync(string studentNumber, string sessionId, string staffNumber, Attended attendance);
}
