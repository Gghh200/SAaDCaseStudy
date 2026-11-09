namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IStudentAttendance
{
    StudentAttendance? LogStudentAttendanceStudent(string studentNumber, string code);
}
