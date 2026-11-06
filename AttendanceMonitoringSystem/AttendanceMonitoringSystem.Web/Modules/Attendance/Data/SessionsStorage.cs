using PgrStudentManagement.Web.Modules.Attendance.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Data;

public class SessionsStorage
{
    private readonly List<Session> _sessions =
    [
        new Session
        {
            SessionId = "S100001",
            Time = new DateTime(),
        },
        new Session
        {
            SessionId = "S100002",
            Time = new DateTime()
        }
    ];

    private readonly List<StudentAssignment> _studentAssignment =
    [
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100001",
        },
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100002",
        }
    ];

        private readonly List<StaffAssignment> _staffAssignments =
    [
        new StaffAssignment
        {
            SessionId = "S100001",
            StaffNumber = "STAFF001",
        },
        new StaffAssignment
        {
            SessionId = "S100001",
            StaffNumber = "STAFF002",
        }
    ];

    public IReadOnlyList<Session> GetSessions()
    {
        return _sessions.AsReadOnly();
    }

    public Session? GetSession(string sessionId)
    {
        return _sessions.FirstOrDefault(
            student => student.SessionId == sessionId);
    }

    public bool SessionIdExists(string sessionId)
    {
        return _sessions.Any(
            student => student.SessionId == sessionId);
    }

    public IReadOnlyList<StudentAssignment> GetAssignmentsForStudent(string studentNumber)
    {
        return _studentAssignment
            .Where(a => string.Equals(a.StudentNumber, studentNumber, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<StaffAssignment> GetAssignmentsForStaff(string staffNumber)
    {
        return _staffAssignments
            .Where(a => string.Equals(a.StaffNumber, staffNumber, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }
}
