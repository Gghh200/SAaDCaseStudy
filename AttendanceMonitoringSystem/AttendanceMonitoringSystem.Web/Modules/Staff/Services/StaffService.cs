using PgrStudentManagement.Web.Modules.Staff.Contracts;
using PgrStudentManagement.Web.Modules.Staff.Data;
using PgrStudentManagement.Web.Modules.Staff.Models;
using PgrStudentManagement.Web.Modules.Students.Contracts;

namespace PgrStudentManagement.Web.Modules.Staff.Services;

public class StaffService : IStaffLookup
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

    public IReadOnlyList<TeachingStaff> GetStaffMultiple()
    {
        return _staffStorage
            .GetStaffMultiple()
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToList();
    }

    public TeachingStaff? GetStaff(string staffNumber)
    {
        return _staffStorage.GetStaff(staffNumber);
    }

    public StaffSummary? GetStaffSummary(string staffNumber)
    {
        var student = _staffStorage.GetStaff(staffNumber);
        if (student is null)
        {
            return null;
        }

        return new StaffSummary(
            student.StaffNumber,
            student.FullName);
    }
}
