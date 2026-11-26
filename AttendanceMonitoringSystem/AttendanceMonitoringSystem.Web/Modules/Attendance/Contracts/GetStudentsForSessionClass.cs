using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public class GetStudentsForSessionClass : IGetStudentsForSession
{
    private readonly SessionDao _sessionDao;
    public GetStudentsForSessionClass(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

    public async Task<IReadOnlyList<StudentAssignment>> GetStudentsForSessionAsync(string sessionId)
    {
        return await _sessionDao.GetStudentsForSessionAsync(sessionId);
    }
}