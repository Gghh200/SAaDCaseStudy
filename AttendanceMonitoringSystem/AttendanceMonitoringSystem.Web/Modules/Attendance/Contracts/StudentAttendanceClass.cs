using PgrStudentManagement.Web.Modules.Attendance.Data;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public class StudentAttendanceClass : IStudentAttendance
{
    private readonly SessionsStorage _sessionsStorage;

    public StudentAttendanceClass(SessionsStorage sessionsStorage)
    {
        _sessionsStorage = sessionsStorage;
    }

    public void LogStudentAttendanceStudent(string studentNumber, string code)
    {
        _sessionsStorage.StudentAttendanceStudent(studentNumber, code);
    }
}