using PgrStudentManagement.Web.Modules.Attendance.Contracts;
using PgrStudentManagement.Web.Modules.Attendance.Data;
using PgrStudentManagement.Web.Modules.Attendance.Models;
using PgrStudentManagement.Web.Modules.Staff.Contracts;
using PgrStudentManagement.Web.Modules.Students.Contracts;

namespace PgrStudentManagement.Web.Modules.Attendance.Services;

public class SessionService : IMarkStudentAttendance
{
    private readonly SessionsStorage _sessionStorage;
    private readonly IStudentLookup _studentLookup;
    private readonly IStaffLookup _staffLookup;

    public SessionService(
        SessionsStorage sessionsStorage,
        IStudentLookup studentLookup,
        IStaffLookup staffLookup)
    {
        _sessionStorage = sessionsStorage;
        _studentLookup = studentLookup;
        _staffLookup = staffLookup;
    }

    public IReadOnlyList<StaffAssignment>? GetStaffAssignments(string staffNumber)
    {
        StudentSummary? student = _studentLookup.GetStudentSummary(staffNumber);

        if(student == null)
        {
            return null;
        }

        return _sessionStorage.GetAssignmentsForStaff(staffNumber).ToList();
    }

    public IReadOnlyList<StudentAssignment>? GetStudentsForSession(string sessionId)
    {
        bool sessionExists = _sessionStorage.SessionIdExists(sessionId);

        if(!sessionExists)
        {
            return null;
        }
        
        return _sessionStorage.GetStudentsForSession(sessionId).ToList();
    }

    public bool? LogStudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, bool attendance)
    {
        StaffSummary? staff = _staffLookup.GetStaffSummary(staffNumber);
        StudentSummary? student = _studentLookup.GetStudentSummary(studentNumber);
        bool sessionExists = _sessionStorage.SessionIdExists(sessionId);

        if(staff == null || student == null || !sessionExists )
        {
            return null;
        }

        _sessionStorage.MarkStudentAttendanceStaff(studentNumber, sessionId, staffNumber, attendance);
        return true;
    }

    public MarkStudentAttendance? LogStudentAttendanceStudent(string studentNumber, string code)
    {
        StudentSummary? student = _studentLookup.GetStudentSummary(studentNumber);

        if(student == null )
        {
            return new MarkStudentAttendance(null);
        }

        _sessionStorage.MarkStudentAttendanceStudent(studentNumber, code);
        return new MarkStudentAttendance(true);
    }
}
