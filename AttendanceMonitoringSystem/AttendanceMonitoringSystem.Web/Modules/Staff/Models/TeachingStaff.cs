using System.ComponentModel.DataAnnotations;

namespace PgrStudentManagement.Web.Modules.Staff.Models;

public class TeachingStaff
{
    [Key]
    [MaxLength(20)]
    public string StaffNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty; 

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";
}
