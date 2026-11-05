using PgrStudentManagement.Web.Modules.AcademicSupervisors.Models;

namespace PgrStudentManagement.Web.Modules.AcademicSupervisors.Data;

public class AcademicSupervisorStorage
{
    private readonly List<AcademicSupervisor> _academicSupervisors =
    [
        new AcademicSupervisor
        {
            TutorNumber = "Tutor001",
            FirstName = "Alan",
            LastName = "Turing",
            EmailAddress = "alan.turing@university.ac.uk",
            EmploymentType = SupervisorEmploymentType.InstitutionEmployed,
            TrainingCompleted = true,
            EligibleRoles =
            [
                SupervisoryRole.DirectorOfStudies,
                SupervisoryRole.FirstSupervisor,
                SupervisoryRole.SecondSupervisor,
                SupervisoryRole.Adviser
            ]
        },
        new AcademicSupervisor
        {
            TutorNumber = "Tutor002",
            FirstName = "Grace",
            LastName = "Hopper",
            EmailAddress = "grace.hopper@university.ac.uk",
            EmploymentType = SupervisorEmploymentType.InstitutionEmployed,
            TrainingCompleted = true,
            EligibleRoles =
            [
                SupervisoryRole.DirectorOfStudies,
                SupervisoryRole.FirstSupervisor,
                SupervisoryRole.SecondSupervisor,
                SupervisoryRole.Adviser
            ]
        },
        new AcademicSupervisor
        {
            TutorNumber = "Tutor003",
            FirstName = "Ada",
            LastName = "Lovelace",
            EmailAddress = "ada.lovelace@external-partner.org",
            EmploymentType = SupervisorEmploymentType.External,
            TrainingCompleted = true,
            EligibleRoles =
            [
                SupervisoryRole.SecondSupervisor,
                SupervisoryRole.Adviser
            ]
        },
        new AcademicSupervisor
        {
            TutorNumber = "Tutor004",
            FirstName = "John",
            LastName = "von Neumann",
            EmailAddress = "john.vonneumann@university.ac.uk",
            EmploymentType = SupervisorEmploymentType.InstitutionEmployed,
            TrainingCompleted = false,
            EligibleRoles =
            [
                SupervisoryRole.SecondSupervisor,
                SupervisoryRole.Adviser
            ]
        }
    ];

    private readonly List<Tutor> _Tutors =
    [
        new Tutor
        {
            StudentNumber = "S100001",
            TutorId = "Tutor001",
            Role = SupervisoryRole.DirectorOfStudies,
            StartDate = new DateTime(2025, 10, 1),
            EndDate = null,
            ExceptionAuthorised = false
        },
        new Tutor
        {
            StudentNumber = "S100001",
            TutorId = "Tutor002",
            Role = SupervisoryRole.FirstSupervisor,
            StartDate = new DateTime(2025, 10, 1),
            EndDate = null,
            ExceptionAuthorised = false
        }
    ];

    public IReadOnlyList<AcademicSupervisor> GetAcademicSupervisors()
    {
        return _academicSupervisors.AsReadOnly();
    }

    public AcademicSupervisor? GetAcademicSupervisor(string TutorNumber)
    {
        return _academicSupervisors.FirstOrDefault(
            s => string.Equals(s.TutorNumber, TutorNumber, StringComparison.OrdinalIgnoreCase));
    }

    public bool TutorNumberExists(string TutorNumber)
    {
        return _academicSupervisors.Any(
            s => string.Equals(s.TutorNumber, TutorNumber, StringComparison.OrdinalIgnoreCase));
    }

    public void AddAcademicSupervisor(AcademicSupervisor supervisor)
    {
        _academicSupervisors.Add(supervisor);
    }

    public void UpdateAcademicSupervisor(AcademicSupervisor supervisor)
    {
        var index = _academicSupervisors.FindIndex(
            s => string.Equals(s.TutorNumber, supervisor.TutorNumber, StringComparison.OrdinalIgnoreCase));

        if (index >= 0)
        {
            _academicSupervisors[index] = supervisor;
        }
    }

    public IReadOnlyList<Tutor> GetAssignmentsForStudent(string studentNumber)
    {
        return _Tutors
            .Where(a => string.Equals(a.StudentNumber, studentNumber, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Tutor> GetAssignmentsForSupervisor(string TutorNumber)
    {
        return _Tutors
            .Where(a => string.Equals(a.TutorId, TutorNumber, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public void AddTutor(Tutor assignment)
    {
        _Tutors.Add(assignment);
    }

    public void UpdateTutor(Tutor assignment)
    {
        var index = _Tutors.FindIndex(
            a => string.Equals(a.StudentNumber, assignment.StudentNumber, StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(a.TutorId, assignment.TutorId, StringComparison.OrdinalIgnoreCase) &&
                 a.Role == assignment.Role &&
                 a.StartDate == assignment.StartDate);

        if (index >= 0)
        {
            _Tutors[index] = assignment;
        }
    }
}
