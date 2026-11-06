namespace PgrStudentManagement.Web.Modules.Staffs.Models;

public class Staff
{
    public string StaffNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public string Title { get; set; } = string.Empty; 
}
