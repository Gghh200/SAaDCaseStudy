using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public record GetStudentsForSession(
    IReadOnlyList<StudentAssignment> Assignments
);
