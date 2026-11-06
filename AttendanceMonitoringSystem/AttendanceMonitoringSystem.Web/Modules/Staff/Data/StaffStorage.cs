using PgrStudentManagement.Web.Modules.Staffs.Models;

namespace PgrStudentManagement.Web.Modules.Staffs.Data;

public class StaffStorage
{
    private readonly List<Staff> _Staffs =
    [
        new Staff
        {
            StaffNumber = "STAFF001",
            FirstName = "Alan",
            LastName = "Turing",
        },
        new Staff
        {
            StaffNumber = "STAFF002",
            FirstName = "Grace",
            LastName = "Hopper",
        },
        new Staff
        {
            StaffNumber = "STAFF003",
            FirstName = "Ada",
            LastName = "Lovelace",
        },
        new Staff
        {
            StaffNumber = "STAFF004",
            FirstName = "John",
            LastName = "von Neumann",
        }
    ];

    public IReadOnlyList<Staff> GetStaffMultiple()
    {
        return _Staffs.AsReadOnly();
    }

    public Staff? GetStaff(string staffNumber)
    {
        return _Staffs.FirstOrDefault(
            s => string.Equals(s.StaffNumber, staffNumber, StringComparison.OrdinalIgnoreCase));
    }

    public bool StaffNumberExists(string staffNumber)
    {
        return _Staffs.Any(
            s => string.Equals(s.StaffNumber, staffNumber, StringComparison.OrdinalIgnoreCase));
    }
}
