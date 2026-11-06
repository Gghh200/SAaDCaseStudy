namespace PgrStudentManagement.Web.Modules.Attendance.Models;

public class Attendance
{
    public string SessionId { get; set; } = string.Empty;

    public string TutorId { get; set; } = string.Empty;

    public DateTime Time { get; set; }
}
