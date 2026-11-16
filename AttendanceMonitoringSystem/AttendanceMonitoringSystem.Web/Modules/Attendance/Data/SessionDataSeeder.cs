using Microsoft.EntityFrameworkCore;
using PgrStudentManagement.Web.Modules.Staff.Models;

namespace PgrStaffManagement.Web.Modules.Staffs.Data;

public static class SessionDataSeeder {
    public static async Task SeedAsync (StudentManagementDbContext context) {
        if (await context.Staff.AnyAsync()) {
            return;
        }

        TeachingStaff StaffOne = new TeachingStaff {
            StaffNumber ="S100001",
            FirstName = "Alex",
            LastName = "Morgan",
            Title = "Tutor"
        };

        TeachingStaff StaffTwo = new TeachingStaff {
            StaffNumber ="S100002",
            FirstName = "Jim",
            LastName = "Smith",
            Title = "Tutor"
        };

        TeachingStaff StaffThree = new TeachingStaff {
            StaffNumber ="S100003",
            FirstName = "Joe",
            LastName = "Jones",
            Title = "Tutor"
        };

        TeachingStaff StaffFour = new TeachingStaff {
            StaffNumber ="S100004",
            FirstName = "Sam",
            LastName = "Jackson",
            Title = "Tutor"
        };

        context.Staff.AddRange(
        StaffOne,
        StaffTwo,
        StaffThree,
        StaffFour);

await context.SaveChangesAsync();
}
}