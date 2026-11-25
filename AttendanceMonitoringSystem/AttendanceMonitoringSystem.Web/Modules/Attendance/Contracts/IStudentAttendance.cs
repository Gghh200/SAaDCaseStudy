namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IStudentAttendance
{
    Task<bool> StudentAttendanceStudentAsync(string studentNumber, string code);
}
