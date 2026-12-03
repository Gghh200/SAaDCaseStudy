using Microsoft.EntityFrameworkCore;
using AttendanceMonitoringSystem.Web.Modules.Admin.Models;
using AttendanceMonitoringSystem.Web.Modules.Staff.Models;

namespace PgrStaffManagement.Web.Modules.Staffs.Data;

public static class StaffDataSeeder {
    public static async Task SeedAsync (StudentManagementDbContext context) {
        if (await context.Staff.AnyAsync()) {
            return;
        }

        TeachingStaff StaffOne = new TeachingStaff {
            StaffNumber ="S100001",
            FirstName = "Alex",
            LastName = "Morgan",
            Title = "Tutor",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Tutor,
            Salt = "afser"
        };

        TeachingStaff StaffTwo = new TeachingStaff {
            StaffNumber ="S100002",
            FirstName = "Jim",
            LastName = "Smith",
            Title = "Tutor",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Tutor,
            Salt = "afser"
        };

        TeachingStaff StaffThree = new TeachingStaff {
            StaffNumber ="S100003",
            FirstName = "Joe",
            LastName = "Jones",
            Title = "Tutor",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Tutor,
            Salt = "afser"
        };

        TeachingStaff StaffFour = new TeachingStaff {
            StaffNumber ="S100004",
            FirstName = "Sam",
            LastName = "Jackson",
            Title = "Tutor",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Tutor,
            Salt = "afser"
        };

        context.Staff.AddRange(
        StaffOne,
        StaffTwo,
        StaffThree,
        StaffFour);

await context.SaveChangesAsync();
}
}