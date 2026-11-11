namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IStudentAttendance
{
    void LogStudentAttendanceStudent(string studentNumber, string code);
}
