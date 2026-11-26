using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;
using AttendanceMonitoringSystem.Web.Modules.Sessions.Models;
using AttendanceMonitoringSystem.Web.Modules.Staff.Contracts;
using AttendanceMonitoringSystem.Web.Modules.Students.Contracts;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Services;

public class SessionService
{
    private readonly SessionDao _sessionDao;
    private readonly IStudentLookup _studentLookup;
    private readonly IStaffLookup _staffLookup;

    public SessionService(
        SessionDao sessionDao,
        IStudentLookup studentLookup,
        IStaffLookup staffLookup)
    {
        _sessionDao = sessionDao;
        _studentLookup = studentLookup;
        _staffLookup = staffLookup;
    }

    public async Task<IReadOnlyList<StaffAssignment>> GetStaffAssignments(string staffNumber, CancellationToken cancellationToken = default)
    {
        return (await _sessionDao.GetAssignmentsForStaffAsync(staffNumber, cancellationToken))
            .OrderBy(session => session.SessionId)
            .ToList();
    }

    public async Task<IReadOnlyList<StudentAssignment>> GetStudentsForSession(string sessionId, CancellationToken cancellationToken = default)
    {
        bool sessionExists = await _sessionDao.SessionIdExistsAsync(sessionId);

        if(!sessionExists)
        {
            return [];
        }
        
        return (await _sessionDao.GetStudentsForSessionAsync(sessionId, cancellationToken)).ToList();
    }

    public async Task<bool?> LogStudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        StaffSummary? staff = await _staffLookup.GetStaffSummaryAsync(staffNumber);
        StudentSummary? student = await _studentLookup.GetStudentSummaryAsync(studentNumber);
        bool sessionExists = await _sessionDao.SessionIdExistsAsync(sessionId);

        if(staff == null || student == null || !sessionExists )
        {
            return null;
        }

        await _sessionDao.StudentAttendanceStaffAsync(studentNumber, sessionId, staffNumber, attendance);
        return true;
    }

    public async Task<bool> LogStudentAttendanceStudent(string studentNumber, string code)
    {
        StudentSummary? student = await _studentLookup.GetStudentSummaryAsync(studentNumber);

        if(student != null )
        {
            return await _sessionDao.StudentAttendanceStudentAsync(studentNumber, code);
        }

        return false;
    }

    public async Task<string?> GetCode(string sessionId)
    {
        return await _sessionDao.GetCode(sessionId);
    }
}
