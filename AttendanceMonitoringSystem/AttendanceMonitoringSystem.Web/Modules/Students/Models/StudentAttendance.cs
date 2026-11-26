using System.ComponentModel.DataAnnotations;

namespace AttendanceMonitoringSystem.Adapters.Web.Student.Models;

public sealed class StudentAttendanceViewModel
{
    [Required]
    public string StudentNumber { get; set; } = string.Empty;

    [Required]
    public string Code { get; set; } = string.Empty;
}