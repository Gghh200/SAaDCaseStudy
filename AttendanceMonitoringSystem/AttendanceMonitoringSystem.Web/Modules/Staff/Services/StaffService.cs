using PgrStaffManagement.Web.Modules.Staff.Data.Daos;
using PgrStudentManagement.Web.Modules.Attendance.Contracts;
using PgrStudentManagement.Web.Modules.Attendance.Models;
using PgrStudentManagement.Web.Modules.Sessions.Models;
using PgrStudentManagement.Web.Modules.Staff.Data;
using PgrStudentManagement.Web.Modules.Staff.Models;

namespace PgrStudentManagement.Web.Modules.Staff.Services;

public class StaffService
{
    private readonly IStudentAttendanceStaff _studentAttendanceStaff;
    private readonly IGetAssignments _getAssignments;
    private readonly IGetStudentsForSession _getStudentsForSession;
    private readonly StaffDao _staffDao;

    public StaffService(
        IStudentAttendanceStaff studentAttendanceStaff, IGetAssignments getAssignments, IGetStudentsForSession getStudentsForSession, StaffDao staffDao)
    {
        _studentAttendanceStaff = studentAttendanceStaff;
        _getAssignments = getAssignments;
        _getStudentsForSession = getStudentsForSession;
        _staffDao = staffDao;
    }

    public async Task<IReadOnlyList<TeachingStaff>> GetStaffMultiple(CancellationToken cancellationToken = default)
    {
         var staff = await _staffDao.GetStaffAsyncMultiple(cancellationToken);

        return staff
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .ThenBy(student => student.StaffNumber)
            .ToList();
    }

    public Task<TeachingStaff?> GetStaffAsync(
        string studentNumber,
        CancellationToken cancellationToken = default)
    {
        return _staffDao.GetStaffAsync(
            studentNumber,
            cancellationToken);
    }

    public void StudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        _studentAttendanceStaff.LogStudentAttendanceStaff(studentNumber, sessionId, staffNumber, attendance);
    }

    public IReadOnlyList<StaffAssignment> GetAssignments(string studentNumber)
    {
        return _getAssignments.GetStaffAssignments(studentNumber);
    }

    public IReadOnlyList<StudentAssignment> GetStudentsForSession(string sessionId)
    {
        return _getStudentsForSession.GetStudentsForSession(sessionId);
    }
}
