using Microsoft.AspNetCore.Mvc;
using PgrStudentManagement.Web.Modules.Staffs.Models;
using PgrStudentManagement.Web.Modules.Staffs.Services;

namespace PgrStudentManagement.Web.Modules.Staffs.Controllers;

public class StaffsController : Controller
{
    private readonly StaffService _supervisorService;

    public StaffsController(StaffService supervisorService)
    {
        _supervisorService = supervisorService;
    }

    public IActionResult Index()
    {
        var supervisors = _supervisorService.GetSupervisors();
        return View(supervisors);
    }

    public IActionResult Details(string TutorNumber)
    {
        var supervisor = _supervisorService.GetSupervisor(TutorNumber);
        if (supervisor is null)
        {
            return View("SupervisorNotFound");
        }

        return View(supervisor);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var supervisor = new Staff
        {
            EmploymentType = SupervisorEmploymentType.InstitutionEmployed,
            TrainingCompleted = true,
            EligibleRoles =
            [
                SupervisoryRole.DirectorOfStudies,
                SupervisoryRole.FirstSupervisor,
                SupervisoryRole.SecondSupervisor,
                SupervisoryRole.Adviser
            ]
        };

        return View(supervisor);
    }

    [HttpPost]
    public IActionResult Create(Staff supervisor, List<SupervisoryRole> eligibleRoles)
    {
        if (!ModelState.IsValid)
        {
            return View(supervisor);
        }

        if (eligibleRoles is not null && eligibleRoles.Count > 0)
        {
            supervisor.EligibleRoles = new HashSet<SupervisoryRole>(eligibleRoles);
        }

        var result = _supervisorService.CreateSupervisor(supervisor);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(
<<<<<<<< HEAD:AttendanceMonitoringSystem/AttendanceMonitoringSystem.Web/Modules/Staff/Controllers/AcademicSupervisorsController.cs
                nameof(Staff.StaffNumber),
========
                nameof(AcademicSupervisor.TutorNumber),
>>>>>>>> bb8b50babef8a95ac0fc58480da4e14d09d1b5f8:PgrStudentManagement-Week4-Solution-main/PgrStudentManagement.Web/Modules/Staff/Controllers/StaffController.cs
                result.ErrorMessage!);

            return View(supervisor);
        }

        return RedirectToAction(
            nameof(Details),
            new { TutorNumber = supervisor.TutorNumber });
    }

    public IActionResult SupervisoryTeam(string studentNumber)
    {
        var student = _supervisorService.GetStudentSummary(studentNumber);
        if (student is null)
        {
            return View("StudentNotFound");
        }

        var assignments = _supervisorService.GetAssignmentsForStudent(studentNumber);
        var assessment = _supervisorService.EvaluateSupervisoryTeam(studentNumber);

        var items = assignments.Select(a => new SupervisoryTeamItemViewModel
        {
            Assignment = a,
<<<<<<<< HEAD:AttendanceMonitoringSystem/AttendanceMonitoringSystem.Web/Modules/Staff/Controllers/AcademicSupervisorsController.cs
            Supervisor = _supervisorService.GetSupervisor(a.StaffNumber)
========
            Supervisor = _supervisorService.GetSupervisor(a.TutorId)
>>>>>>>> bb8b50babef8a95ac0fc58480da4e14d09d1b5f8:PgrStudentManagement-Week4-Solution-main/PgrStudentManagement.Web/Modules/Staff/Controllers/StaffController.cs
        }).ToList();

        var viewModel = new SupervisoryTeamViewModel
        {
            Student = student,
            Assignments = items.AsReadOnly(),
            Assessment = assessment
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Assign(string studentNumber)
    {
        var student = _supervisorService.GetStudentSummary(studentNumber);
        if (student is null)
        {
            return View("StudentNotFound");
        }

        var viewModel = new AssignSupervisorViewModel
        {
            StudentNumber = studentNumber,
            Student = student,
            AvailableSupervisors = _supervisorService.GetSupervisors()
        };

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Assign(AssignSupervisorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Student = _supervisorService.GetStudentSummary(model.StudentNumber);
            model.AvailableSupervisors = _supervisorService.GetSupervisors();
            return View(model);
        }

        var (outcome, errorMessage) = _supervisorService.AssignSupervisor(
            model.StudentNumber,
            model.TutorNumber,
            model.Role,
            model.StartDate,
            model.ExceptionAuthorised);

        if (outcome != AssignmentOutcome.Created)
        {
            ModelState.AddModelError(string.Empty, errorMessage ?? "Failed to assign supervisor.");
            model.Student = _supervisorService.GetStudentSummary(model.StudentNumber);
            model.AvailableSupervisors = _supervisorService.GetSupervisors();
            return View(model);
        }

        return RedirectToAction(
            nameof(SupervisoryTeam),
            new { studentNumber = model.StudentNumber });
    }
}
