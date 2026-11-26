using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public class GetAssignmentsClass : IGetAssignments
{
    private readonly SessionDao _sessionDao;

    public GetAssignmentsClass(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

    public async Task<IReadOnlyList<StaffAssignment>> GetAssignmentsForStaffAsync(string staffNumber)
    {
        return await _sessionDao.GetAssignmentsForStaffAsync(staffNumber);
    }
}