using System.ComponentModel.DataAnnotations;
namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

public class StaffAssignment
{
    [Key]
    public string AssignmentId { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public string StaffNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime Time { get; set; }
}
