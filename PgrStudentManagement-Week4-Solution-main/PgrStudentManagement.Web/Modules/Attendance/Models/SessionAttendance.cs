namespace PgrStudentManagement.Web.Modules.Attendance.Models;

public class SessionAttendance
{
    public string SessionId { get; set; } = string.Empty;

    public string StudentNumber { get; set; } = string.Empty;

    public string? ModifiedBy { get; set; } = string.Empty;

    public DateTime? ModifiedOn { get; set; }

    public bool Attended { get; set; }
}