using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public interface IGetAssignments
{
    IReadOnlyList<StaffAssignment> GetStaffAssignments(string staffNumber);
}
