using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using EmpSystem.Models;

namespace EmpSystem.Services;

public class EmployeeService : IEmployeeService
{
    private static readonly ConcurrentDictionary<string, Employee> _employees = new(StringComparer.OrdinalIgnoreCase);
    private static int _autoId = 1;
    private static readonly object _lock = new();

    static EmployeeService()
    {
        // Pre-seed sample employees for immediate visibility
        SeedEmployee("EMP-101", "Sarah Connor", "sarah.connor@cyberdyne.com", "Engineering", "Principal Systems Architect");
        SeedEmployee("EMP-102", "Tony Stark", "tony.stark@starkenterprises.com", "Executive", "Chief Technology Officer");
        SeedEmployee("EMP-103", "Bruce Wayne", "bruce.wayne@waynecorp.com", "Security", "Head of Security Intelligence");
        SeedEmployee("EMP-104", "Ada Lovelace", "ada.lovelace@computing.org", "Data & AI", "Lead Research Scientist");
    }

    private static void SeedEmployee(string empId, string name, string email, string dept, string position)
    {
        var emp = new Employee
        {
            Id = _autoId++,
            EmployeeId = empId,
            FullName = name,
            Email = email,
            Department = dept,
            Position = position,
            JoiningDate = DateTime.UtcNow.AddMonths(-new Random().Next(1, 12)),
            Status = "Active"
        };
        _employees[empId] = emp;
    }

    public IReadOnlyList<Employee> GetAllEmployees()
    {
        return _employees.Values.OrderByDescending(e => e.Id).ToList();
    }

    public Employee? GetEmployeeById(string employeeId)
    {
        if (string.IsNullOrWhiteSpace(employeeId)) return null;
        _employees.TryGetValue(employeeId.Trim(), out var emp);
        return emp;
    }

    public string Register(string fullName, string employeeId, string email, string department, string position)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "Failed: Full Name is required";

        if (string.IsNullOrWhiteSpace(employeeId))
            return "Failed: Employee ID is required";

        if (!Regex.IsMatch(employeeId.Trim(), @"^EMP-\d{3,}$", RegexOptions.IgnoreCase))
            return "Failed: Employee ID must match EMP-xxx format";

        if (string.IsNullOrWhiteSpace(email))
            return "Failed: Email is required";

        if (!Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return "Failed: Invalid email address format";

        if (string.IsNullOrWhiteSpace(department))
            return "Failed: Department is required";

        if (string.IsNullOrWhiteSpace(position))
            return "Failed: Position is required";

        var trimmedId = employeeId.Trim();
        var trimmedEmail = email.Trim();

        lock (_lock)
        {
            if (_employees.ContainsKey(trimmedId))
                return $"Failed: Employee ID '{trimmedId}' already exists";

            if (_employees.Values.Any(e => e.Email.Equals(trimmedEmail, StringComparison.OrdinalIgnoreCase)))
                return $"Failed: Email '{trimmedEmail}' is already registered";

            var newEmp = new Employee
            {
                Id = _autoId++,
                EmployeeId = trimmedId,
                FullName = fullName.Trim(),
                Email = trimmedEmail,
                Department = department.Trim(),
                Position = position.Trim(),
                JoiningDate = DateTime.UtcNow,
                Status = "Active"
            };

            _employees[trimmedId] = newEmp;
        }

        return "Success: Registration Successful";
    }

    public string RegisterEmployee(EmployeeRegistrationViewModel model)
    {
        if (model == null) return "Failed: Invalid data";
        return Register(model.FullName, model.EmployeeId, model.Email, model.Department, model.Position);
    }
}
