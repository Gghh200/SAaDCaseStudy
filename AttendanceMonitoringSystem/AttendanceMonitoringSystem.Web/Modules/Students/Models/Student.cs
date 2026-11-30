using System.ComponentModel.DataAnnotations;
using AttendanceMonitoringSystem.Web.Modules.Admin.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Students.Models;

public class Student
{
    [Key]
    [MaxLength(20)]
    public string StudentNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public Roles Role { get; set; }
    
    [Required]
    public string Salt { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";
}
