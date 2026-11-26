using System.ComponentModel.DataAnnotations;

namespace AttendanceMonitoringSystem.Adapters.Web.Staff.Models;

public sealed class StaffLoginViewModel
{
    [Required]
    public string StaffNumber { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}