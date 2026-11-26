using AttendanceMonitoringSystem.Web.Modules.Sessions.Models;
using System.ComponentModel.DataAnnotations;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

public class StudentAssignment
{
    [Key]
    public string AssignmentId { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;

    public string StudentNumber { get; set; } = string.Empty;

    public Attended Attended { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
