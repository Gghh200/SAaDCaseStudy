using Microsoft.EntityFrameworkCore;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;
using AttendanceMonitoringSystem.Web.Modules.Sessions.Models;
namespace PgrStaffManagement.Web.Modules.Sessions.Data.Daos;

public class SessionDao
{
    private readonly StudentManagementDbContext _context;

    public SessionDao(StudentManagementDbContext context)
    {
        _context = context;
    }

        public async Task<IReadOnlyList<Session>> GetSessionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Sessions
            .AsNoTracking()
            .OrderBy(Session => Session.SessionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Session?> GetSessionAsync(
        string SessionId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Sessions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                Session => Session.SessionId == SessionId,
                cancellationToken);
    }

    public async Task<bool> SessionIdExistsAsync(
        string SessionId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Sessions
            .AnyAsync(
                Session => Session.SessionId == SessionId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<StudentAssignment>> GetStudentsForSessionAsync(string sessionId, CancellationToken cancellationToken = default)
    {

        return await _context.StudentAssignment
            .AsNoTracking()
            .Where(Session => Session.SessionId == sessionId)
            .ToListAsync(cancellationToken);
    }

        public async Task<IReadOnlyList<StaffAssignment>> GetAssignmentsForStaffAsync(string staffNumber, CancellationToken cancellationToken = default)
    {
        return await _context.StaffAssignment
            .AsNoTracking()
            .Where(session => session.StaffNumber == staffNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> StudentAttendanceStudentAsync(string studentNumber, string code, CancellationToken cancellationToken = default)
    {
        StudentAssignment? assignments = await _context.StudentAssignment.FirstOrDefaultAsync(assignments => assignments.StudentNumber == studentNumber && _context.Sessions.Any(session => session.SessionId == assignments.SessionId && session.Code == code));

        if (!(assignments is null))
        {
            assignments.Attended = Attended.Not_Recorded;
            assignments.UpdatedBy = studentNumber;
            assignments.UpdatedOn = new DateTime();
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        return false;
    }

    public async Task StudentAttendanceStaffAsync(string studentNumber, string sessionId, string staffNumber, Attended attendance, CancellationToken cancellationToken = default)
    {
        StaffAssignment? staffAssignments = await _context.StaffAssignment.FirstOrDefaultAsync(assignment => assignment.SessionId == sessionId && assignment.StaffNumber == staffNumber);
        if(!(staffAssignments is null)){
            Console.WriteLine("test");
            var studentAssignment = await _context.StudentAssignment.FirstOrDefaultAsync(assignment => assignment.SessionId == sessionId && assignment.StudentNumber == studentNumber);
            if (!(studentAssignment is null))
            {
                studentAssignment.Attended = attendance;
                studentAssignment.UpdatedBy = staffNumber;
                studentAssignment.UpdatedOn = new DateTime();
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<string?> GetCode(string SessionId, CancellationToken cancellationToken = default)
    {
        return (await _context.Sessions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                Session => Session.SessionId == SessionId,
                cancellationToken))?.Code;
    }
}