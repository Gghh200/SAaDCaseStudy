namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IMarkStudentAttendance
{
    MarkStudentAttendance? LogStudentAttendanceStudent(string studentNumber, string code);
}
