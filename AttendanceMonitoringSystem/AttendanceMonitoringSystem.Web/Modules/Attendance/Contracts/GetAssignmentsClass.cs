using PgrStudentManagement.Web.Modules.Attendance.Data;
using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Contracts;

public class GetAssignmentsClass : IGetAssignments
{
    private readonly SessionsStorage _sessionsStorage;

    public GetAssignmentsClass(SessionsStorage sessionsStorage)
    {
        _sessionsStorage = sessionsStorage;
    }

    public IReadOnlyList<StaffAssignment> GetStaffAssignments(string staffNumber)
    {
        return _sessionsStorage.GetAssignmentsForStaff(staffNumber);
    }
}