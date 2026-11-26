using System.ComponentModel.DataAnnotations;

namespace AttendanceMonitoringSystem.Adapters.Web.Student.Models;

public sealed class StudentLoginViewModel
{
    [Required]
    public string StudentNumber { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}