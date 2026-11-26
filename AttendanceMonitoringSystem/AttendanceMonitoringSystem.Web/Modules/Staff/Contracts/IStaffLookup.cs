namespace AttendanceMonitoringSystem.Web.Modules.Staff.Contracts;

public interface IStaffLookup
{
    Task<StaffSummary?> GetStaffSummaryAsync(string staffNumber);
}
