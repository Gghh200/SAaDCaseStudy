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

    private readonly List<StudentAssignment> _studentAssignments =
    [
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100001",
            Attended = false
        },
        new StudentAssignment
        {
            SessionId = "S100001",
            StudentNumber = "S100002",
            Attended = false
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
        return _studentAssignments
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

    public void MarkStudentAttendanceStudent(string studentNumber, string sessionId)
    {
        int studentAssignmentIndex = _studentAssignments.FindIndex(assignment => assignment.SessionId == sessionId && assignment.StudentNumber == studentNumber);
            if(studentAssignmentIndex != -1){
                _studentAssignments[studentAssignmentIndex].Attended = true;
                _studentAssignments[studentAssignmentIndex].UpdatedBy = studentNumber;
                _studentAssignments[studentAssignmentIndex].UpdatedOn = new DateTime();
            }
    }

    public void MarkStudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, bool attendance)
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
