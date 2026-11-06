namespace PgrStudentManagement.Web.Modules.Staffs.Models;

public record SupervisoryTeamAssessment(
    bool IsComplete,
    IReadOnlyList<string> Issues);
