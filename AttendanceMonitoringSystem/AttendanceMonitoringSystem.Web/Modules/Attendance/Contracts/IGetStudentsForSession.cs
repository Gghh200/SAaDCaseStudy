using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public interface IGetStudentsForSession
{
    Task<IReadOnlyList<StudentAssignment>> GetStudentsForSessionAsync(string sessionId);
}
