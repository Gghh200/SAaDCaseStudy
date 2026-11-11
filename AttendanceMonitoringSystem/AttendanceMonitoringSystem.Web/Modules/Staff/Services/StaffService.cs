using PgrStudentManagement.Web.Modules.Attendance.Contracts;
using PgrStudentManagement.Web.Modules.Attendance.Models;
using PgrStudentManagement.Web.Modules.Sessions.Models;
using PgrStudentManagement.Web.Modules.Staff.Contracts;
using PgrStudentManagement.Web.Modules.Staff.Data;
using PgrStudentManagement.Web.Modules.Staff.Models;

namespace PgrStudentManagement.Web.Modules.Staff.Services;

public class StaffService
{
    private readonly StaffStorage _staffStorage;
    private readonly IStudentAttendanceStaff _studentAttendanceStaff;
    private readonly IGetAssignments _getAssignments;
    private readonly IGetStudentsForSession _getStudentsForSession;
    public StaffService(
        StaffStorage staffStorage, IStudentAttendanceStaff studentAttendanceStaff, IGetAssignments getAssignments, IGetStudentsForSession getStudentsForSession)
    {
        _staffStorage = staffStorage;
        _studentAttendanceStaff = studentAttendanceStaff;
        _getAssignments = getAssignments;
        _getStudentsForSession = getStudentsForSession;
    }

    public IReadOnlyList<TeachingStaff> GetStaffMultiple()
    {
        return _staffStorage
            .GetStaffMultiple()
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToList();
    }

    public TeachingStaff? GetStaff(string staffNumber)
    {
        return _staffStorage.GetStaff(staffNumber);
    }

    public StaffSummary? GetStaffSummary(string staffNumber)
    {
        var student = _staffStorage.GetStaff(staffNumber);
        if (student is null)
        {
            return null;
        }

        return new StaffSummary(
            student.StaffNumber,
            student.FullName);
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
