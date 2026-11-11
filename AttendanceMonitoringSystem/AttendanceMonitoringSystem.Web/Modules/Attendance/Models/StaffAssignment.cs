namespace PgrStudentManagement.Web.Modules.Attendance.Models;

public class StaffAssignment
{
    public string SessionId { get; set; } = string.Empty;
    public string StaffNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime Time { get; set; }
}
