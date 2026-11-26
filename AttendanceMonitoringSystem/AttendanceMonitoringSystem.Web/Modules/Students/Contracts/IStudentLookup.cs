namespace AttendanceMonitoringSystem.Web.Modules.Students.Contracts;

public interface IStudentLookup
{
    Task<StudentSummary?> GetStudentSummaryAsync(string studentNumber);
}
