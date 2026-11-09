namespace PgrStudentManagement.Web.Modules.Attendance.Models;

public class StudentAssignment
{
    public string SessionId { get; set; } = string.Empty;

    public string StudentNumber { get; set; } = string.Empty;

    public bool Attended { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string Code { get; set; } = string.Empty;
}
