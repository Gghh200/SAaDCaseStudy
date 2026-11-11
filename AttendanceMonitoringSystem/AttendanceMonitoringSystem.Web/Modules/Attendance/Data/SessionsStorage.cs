using PgrStudentManagement.Web.Modules.Attendance.Models;
using PgrStudentManagement.Web.Modules.Sessions.Models;

namespace PgrStudentManagement.Web.Modules.Attendance.Data;

public class SessionsStorage
{
    private readonly List<Session> _sessions =
    [
        new Session
        {
            SessionId = "S100001",
            Time = new DateTime(),
            Code = "123456",
            Title = "S1"
        },
        new Session
        {
            SessionId = "S100002",
            Time = new DateTime(),
            Code = "123456",
            Title = "S2"
        }
    ];

    private readonly List<StudentAssignment> _studentAssignments =
    [
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100001",
            Attended = Attended.No
        },
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100002",
            Attended = Attended.No
        }
    ];

        private readonly List<StaffAssignment> _staffAssignments =
    [
        new StaffAssignment
        {
            SessionId = "S100001",
            StaffNumber = "STAFF001",
            Title = "S1",
            Time = new DateTime()
        },
        new StaffAssignment
        {
            SessionId = "S100001",
            StaffNumber = "STAFF002",
            Title = "S2",
            Time = new DateTime()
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

    public IReadOnlyList<StudentAssignment> GetStudentsForSession(string sessionId)
    {
        return _studentAssignments
            .Where(a => string.Equals(a.SessionId, sessionId, StringComparison.OrdinalIgnoreCase))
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

    public void StudentAttendanceStudent(string studentNumber, string code)
    {
        List<StudentAssignment> sessionsAssignments = _studentAssignments.FindAll(assignment => assignment.StudentNumber == studentNumber);
        string? sessionId = _sessions.Find(session => _studentAssignments.Any(assignment => assignment.SessionId == session.SessionId) && session.Code == code)?.SessionId;
        int index = _studentAssignments.FindIndex(assignment => assignment.SessionId == sessionId);
        if(index != -1){
            _studentAssignments[index].Attended = Attended.Yes;
            _studentAssignments[index].UpdatedBy = studentNumber;
            _studentAssignments[index].UpdatedOn = new DateTime();
        }
    }

    public void StudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        int staffAssignmentIndex = _staffAssignments.FindIndex(assignment => assignment.SessionId == sessionId && assignment.StaffNumber == staffNumber);
        if(staffAssignmentIndex != -1){
            int studentAssignmentIndex = _studentAssignments.FindIndex(assignment => assignment.SessionId == _staffAssignments[staffAssignmentIndex].SessionId && assignment.StudentNumber == studentNumber);
            if(studentAssignmentIndex != -1){
                _studentAssignments[studentAssignmentIndex].Attended = attendance;
                _studentAssignments[studentAssignmentIndex].UpdatedBy = staffNumber;
                _studentAssignments[studentAssignmentIndex].UpdatedOn = new DateTime();
            }
        }
    }
}
