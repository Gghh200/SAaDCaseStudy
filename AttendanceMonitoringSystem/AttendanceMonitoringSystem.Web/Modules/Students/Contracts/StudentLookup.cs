using PgrStudentManagement.Web.Modules.Students.Data;

namespace PgrStudentManagement.Web.Modules.Students.Contracts;

public class StudentLookup : IStudentLookup
{
    private readonly StudentStorage _studentStorage;

    public StudentLookup(StudentStorage studentStorage)
    {
        _studentStorage = studentStorage;
    }

    public StudentSummary? GetStudentSummary(string studentNumber)
    {
        var student = _studentStorage.GetStudent(studentNumber);
        if (student is null)
        {
            return null;
        }

        return new StudentSummary(
            student.StudentNumber,
            student.FullName);
    }
}