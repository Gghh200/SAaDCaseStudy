using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IGetStudentsForSession
{
    IReadOnlyList<StudentAssignment> GetStudentsForSession(string sessionId);
}
