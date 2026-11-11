namespace PgrStudentManagement.Web.Modules.Attendance.Models;

public class Session
{
    public string SessionId { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}
