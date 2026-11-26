using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public record GetStudentsForSession(
    IReadOnlyList<StudentAssignment> Assignments
);
