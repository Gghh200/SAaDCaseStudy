using PgrStudentManagement.Web.Modules.Staffs.Data;
using PgrStudentManagement.Web.Modules.Staffs.Models;
using PgrStudentManagement.Web.Modules.Students.Contracts;

namespace PgrStudentManagement.Web.Modules.Staffs.Services;

public class StaffService
{
    private readonly StaffStorage _staffStorage;
    private readonly IStudentLookup _studentLookup;

    public StaffService(
        StaffStorage staffStorage,
        IStudentLookup studentLookup)
    {
        _staffStorage = staffStorage;
        _studentLookup = studentLookup;
    }

    public IReadOnlyList<Staff> GetStaffMultiple()
    {
        return _staffStorage
            .GetStaffMultiple()
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToList();
    }

    public Staff? GetStaff(string staffNumber)
    {
        return _staffStorage.GetStaff(staffNumber);
    }

    public StudentSummary? GetStudentSummary(string studentNumber)
    {
        return _studentLookup.GetStudentSummary(studentNumber);
    }
}
