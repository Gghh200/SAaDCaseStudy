using PgrStudentManagement.Web.Modules.Attendance.Data;
using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public class GetStudentsForSessionClass : IGetStudentsForSession
{
    private readonly SessionsStorage _sessionsStorage;

    public GetStudentsForSessionClass(SessionsStorage sessionsStorage)
    {
        _sessionsStorage = sessionsStorage;
    }

    public IReadOnlyList<StudentAssignment> GetStudentsForSession(string sessionId)
    {
        return _sessionsStorage.GetStudentsForSession(sessionId);
    }
}