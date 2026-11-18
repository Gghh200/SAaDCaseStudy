using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using PgrStudentManagement.Web.Modules.Attendance.Models;
using PgrStudentManagement.Web.Modules.Sessions.Models;
using PgrStudentManagement.Web.Modules.Staff.Models;

namespace PgrStaffManagement.Web.Modules.Staffs.Data;

public static class SessionDataSeeder {
    public static async Task SeedAsync (StudentManagementDbContext context) {
        if (await context.Sessions.AnyAsync()) {
            return;
        }

        Session SessionOne = new Session {
            SessionId ="S100001",
            Time = new DateTime(),
            Code = "123456",
            Title = "Tutor"
        };

        Session SessionTwo = new Session {
            SessionId ="S100002",
            Time = new DateTime(),
            Code = "123456",
            Title = "Tutor"
        };

        Session SessionThree = new Session {
            SessionId ="S100003",
            Time = new DateTime(),
            Code = "123456",
            Title = "Tutor"
        };

        Session SessionFour = new Session {
            SessionId ="S100004",
            Time = new DateTime(),
            Code = "123456",
            Title = "Tutor"
        };

        context.Sessions.AddRange(
        SessionOne,
        SessionTwo,
        SessionThree,
        SessionFour);

        if (await context.StaffAssignment.AnyAsync()) {
            return;
        }

        StaffAssignment StaffAssignmentOne = new StaffAssignment {
            AssignmentId = "0",
            SessionId = "S100001",
            StaffNumber = "S100001",
            Time = new DateTime(),
            Title = "Tutor"
        };

        context.StaffAssignment.AddRange(
        StaffAssignmentOne);

        if (await context.StudentAssignment.AnyAsync()) {
            return;
        }

        StudentAssignment StudentAssignmentOne = new StudentAssignment {
            AssignmentId = "0",
            SessionId = "S100001",
            StudentNumber = "S100001",
            Attended = Attended.No
        };

        context.StudentAssignment.AddRange(
        StudentAssignmentOne);



await context.SaveChangesAsync();
}
}