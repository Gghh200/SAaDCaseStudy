using System.ComponentModel.DataAnnotations;

namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Models;

public class Session
{
    [Key]
    [MaxLength(20)]
    public string SessionId { get; set; } = string.Empty;

    [Required]
    public DateTime Time { get; set; }

    [Required]
    [Length(6, 6)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Title { get; set; } = string.Empty;
}
