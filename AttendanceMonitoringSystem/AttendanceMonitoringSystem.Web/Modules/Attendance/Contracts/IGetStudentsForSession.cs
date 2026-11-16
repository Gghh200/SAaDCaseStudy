using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IGetStudentsForSession
{
    Task<IReadOnlyList<StudentAssignment>> GetStudentsForSessionAsync(string sessionId);
}
