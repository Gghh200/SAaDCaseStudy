using Microsoft.EntityFrameworkCore;
using AttendanceMonitoringSystem.Web.Modules.Admin.Models;
using AttendanceMonitoringSystem.Web.Modules.Students.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Students.Data;

public static class StudentDataSeeder {
    public static async Task SeedAsync (StudentManagementDbContext context) {
        if (await context.Students.AnyAsync()) {
            return;
        }

        Student studentOne = new Student {
            StudentNumber ="S100001",
            FirstName = "Alex",
            LastName = "Morgan",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Student,
            Salt = "afser"
        };

        Student studentTwo = new Student {
            StudentNumber ="S100002",
            FirstName = "Jim",
            LastName = "Smith",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Student,
            Salt = "afser"
        };

        Student studentThree = new Student {
            StudentNumber ="S100003",
            FirstName = "Joe",
            LastName = "Jones",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Student,
            Salt = "afser"
        };

        Student studentFour = new Student {
            StudentNumber ="S100004",
            FirstName = "Sam",
            LastName = "Jackson",
            Password = "P5qH9SeUTdydjv1vjKqG1/Kc5XgUvP8HOS0NThoEf5s=",
            Role = Roles.Student,
            Salt = "afser"
        };

        context.Students.AddRange(
        studentOne,
        studentTwo,
        studentThree,
        studentFour);

await context.SaveChangesAsync();
}
}