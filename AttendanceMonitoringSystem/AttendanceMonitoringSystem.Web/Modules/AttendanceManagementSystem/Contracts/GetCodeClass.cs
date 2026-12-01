using System.Text;
using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public class GetCodeClass : IGetCode
{
    private readonly SessionDao _sessionDao;

    public GetCodeClass(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

    public async Task<string?> GetCode(string sessionId)
    {
        return await _sessionDao.GetCode(sessionId);
    }
}