using PgrStudentManagement.Web.Modules.Staff.Models;

namespace PgrStudentManagement.Web.Modules.Staff.Data;

public class StaffStorage
{
    private readonly List<TeachingStaff> _Staff =
    [
        new TeachingStaff
        {
            StaffNumber = "STAFF001",
            FirstName = "Alan",
            LastName = "Turing",
        },
        new TeachingStaff
        {
            StaffNumber = "STAFF002",
            FirstName = "Grace",
            LastName = "Hopper",
        },
        new TeachingStaff
        {
            StaffNumber = "STAFF003",
            FirstName = "Ada",
            LastName = "Lovelace",
        },
        new TeachingStaff
        {
            StaffNumber = "STAFF004",
            FirstName = "John",
            LastName = "von Neumann",
        }
    ];

    public IReadOnlyList<TeachingStaff> GetStaffMultiple()
    {
        return _Staff.AsReadOnly();
    }

    public TeachingStaff? GetStaff(string staffNumber)
    {
        return _Staff.FirstOrDefault(
            s => string.Equals(s.StaffNumber, staffNumber, StringComparison.OrdinalIgnoreCase));
    }

    public bool StaffNumberExists(string staffNumber)
    {
        return _Staff.Any(
            s => string.Equals(s.StaffNumber, staffNumber, StringComparison.OrdinalIgnoreCase));
    }
}
