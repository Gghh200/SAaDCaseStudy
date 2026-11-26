
using PgrStaffManagement.Web.Modules.Staff.Data.Daos;

namespace AttendanceMonitoringSystem.Web.Modules.Staff.Contracts;

public class StaffLookup : IStaffLookup
{
    private readonly StaffDao _staffDao;

    public StaffLookup(StaffDao staffDao)
    {
        _staffDao = staffDao;
    }

    public async Task<StaffSummary?> GetStaffSummaryAsync(string staffNumber)
    {
        var staff = await _staffDao.GetStaffAsync(staffNumber);
        if (staff is null)
        {
            return null;
        }

        return new StaffSummary(
            staff.StaffNumber,
            staff.FullName);
    }
}