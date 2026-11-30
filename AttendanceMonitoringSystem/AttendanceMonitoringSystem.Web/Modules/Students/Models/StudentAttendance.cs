using System.ComponentModel.DataAnnotations;

namespace AttendanceMonitoringSystem.Adapters.Web.Student.Models;

public sealed class StudentAttendanceViewModel
{

    [Required]
    public string Code { get; set; } = string.Empty;
}