namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IStudentAttendance
{
    Task StudentAttendanceStudentAsync(string studentNumber, string code);
}
