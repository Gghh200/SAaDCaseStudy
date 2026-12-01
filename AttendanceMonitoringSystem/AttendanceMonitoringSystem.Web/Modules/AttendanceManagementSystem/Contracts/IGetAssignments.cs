using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public interface IGetAssignments
{
    Task<IReadOnlyList<StaffAssignment>> GetAssignmentsForStaffAsync(string staffNumber);
}
