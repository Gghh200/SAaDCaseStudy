using PgrStudentManagement.Web.Modules.Staff.Data;

namespace PgrStudentManagement.Web.Modules.Staff.Contracts;

public class StaffLookup : IStaffLookup
{
    private readonly StaffStorage _staffStorage;

    public StaffLookup(StaffStorage staffStorage)
    {
        _staffStorage = staffStorage;
    }

    public StaffSummary? GetStaffSummary(string staffNumber)
    {
        var staff = _staffStorage.GetStaff(staffNumber);
        if (staff is null)
        {
            return null;
        }

        return new StaffSummary(
            staff.StaffNumber,
            staff.FullName);
    }
}