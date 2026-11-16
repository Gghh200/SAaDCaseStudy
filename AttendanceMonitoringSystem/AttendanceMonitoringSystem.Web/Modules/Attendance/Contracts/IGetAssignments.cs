using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IGetAssignments
{
    Task<IReadOnlyList<StaffAssignment>> GetAssignmentsForStaffAsync(string staffNumber);
}
