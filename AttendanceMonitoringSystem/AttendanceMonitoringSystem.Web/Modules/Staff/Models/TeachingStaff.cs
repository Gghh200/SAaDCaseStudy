namespace PgrStudentManagement.Web.Modules.Staff.Models;

public class TeachingStaff
{
    public string StaffNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public string Title { get; set; } = string.Empty; 
}
