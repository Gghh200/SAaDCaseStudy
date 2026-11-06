using PgrStudentManagement.Web.Modules.Students.Contracts;

namespace PgrStudentManagement.Web.Modules.Staffs.Models;

public class SupervisoryTeamItemViewModel
{
    public required StaffAssignment Assignment { get; set; }
    public Staff? Supervisor { get; set; }
}

public class SupervisoryTeamViewModel
{
    public required StudentSummary Student { get; set; }
    public required IReadOnlyList<SupervisoryTeamItemViewModel> Assignments { get; set; }
    public required SupervisoryTeamAssessment Assessment { get; set; }
}
