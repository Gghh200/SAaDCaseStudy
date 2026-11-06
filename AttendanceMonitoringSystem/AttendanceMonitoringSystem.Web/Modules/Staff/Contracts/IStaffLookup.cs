namespace PgrStudentManagement.Web.Modules.Staff.Contracts;

public interface IStaffLookup
{
    StaffSummary? GetStaffSummary(string staffNumber);
}
