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
        var supervisors = _supervisorService.GetStaffMultiple();
        return View(supervisors);
    }

    public IActionResult Details(string TutorNumber)
    {
        var supervisor = _supervisorService.GetStaff(TutorNumber);
        if (supervisor is null)
        {
            return View("SupervisorNotFound");
        }

        return View(supervisor);
    }
}
