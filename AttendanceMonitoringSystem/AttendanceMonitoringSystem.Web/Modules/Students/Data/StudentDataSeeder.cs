using Microsoft.EntityFrameworkCore;

using PgrStudentManagement.Web.Modules.Students.Models;

namespace PgrStudentManagement.Web.Modules.Students.Data;

public static class StudentDataSeeder {
    public static async Task SeedAsync (StudentManagementDbContext context) {
        if (await context.Students.AnyAsync()) {
            return;
        }

        Student studentOne = new Student {
            StudentNumber ="S100001",
            FirstName = "Alex",
            LastName = "Morgan"
        };

        Student studentTwo = new Student {
            StudentNumber ="S100002",
            FirstName = "Jim",
            LastName = "Smith"
        };

        Student studentThree = new Student {
            StudentNumber ="S100003",
            FirstName = "Joe",
            LastName = "Jones"
        };

        Student studentFour = new Student {
            StudentNumber ="S100004",
            FirstName = "Sam",
            LastName = "Jackson"
        };

        context.Students.AddRange(
        studentOne,
        studentTwo,
        studentThree,
        studentFour);

await context.SaveChangesAsync();
}
}