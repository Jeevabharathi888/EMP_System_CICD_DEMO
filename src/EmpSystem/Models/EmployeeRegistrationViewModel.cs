using System.ComponentModel.DataAnnotations;

namespace EmpSystem.Models;

public class EmployeeRegistrationViewModel
{
    [Required(ErrorMessage = "Employee ID is required")]
    [RegularExpression(@"^EMP-\d{3,}$", ErrorMessage = "Employee ID must follow format 'EMP-xxx' (e.g. EMP-101)")]
    public string EmployeeId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full Name is required")]
    [MinLength(2, ErrorMessage = "Full Name must be at least 2 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "Position / Role is required")]
    public string Position { get; set; } = string.Empty;
}
