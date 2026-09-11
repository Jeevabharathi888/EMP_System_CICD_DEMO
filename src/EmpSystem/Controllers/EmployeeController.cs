using Microsoft.AspNetCore.Mvc;
using EmpSystem.Models;
using EmpSystem.Services;

namespace EmpSystem.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public IActionResult Index(string? search = null, string? department = null)
    {
        var allEmployees = _employeeService.GetAllEmployees();

        if (!string.IsNullOrWhiteSpace(search))
        {
            allEmployees = allEmployees.Where(e =>
                e.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                e.EmployeeId.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                e.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                e.Position.Contains(search, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        if (!string.IsNullOrWhiteSpace(department) && department != "All")
        {
            allEmployees = allEmployees.Where(e =>
                e.Department.Equals(department, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        ViewBag.SearchTerm = search;
        ViewBag.SelectedDepartment = department;
        ViewBag.TotalCount = _employeeService.GetAllEmployees().Count;

        return View(allEmployees);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new EmployeeRegistrationViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(EmployeeRegistrationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = _employeeService.RegisterEmployee(model);

        if (result.StartsWith("Success", StringComparison.OrdinalIgnoreCase))
        {
            TempData["SuccessMessage"] = $"Employee {model.FullName} ({model.EmployeeId}) was successfully registered!";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(string.Empty, result);
        return View(model);
    }
}
