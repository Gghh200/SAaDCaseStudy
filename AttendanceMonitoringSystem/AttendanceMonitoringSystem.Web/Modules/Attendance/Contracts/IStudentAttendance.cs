namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public interface IStudentAttendance
{
    Task<bool> StudentAttendanceStudentAsync(string studentNumber, string code);
}
