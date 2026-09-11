using EmpSystem.Models;

namespace EmpSystem.Services;

public interface IEmployeeService
{
    IReadOnlyList<Employee> GetAllEmployees();
    Employee? GetEmployeeById(string employeeId);
    string Register(string fullName, string employeeId, string email, string department, string position);
    string RegisterEmployee(EmployeeRegistrationViewModel model);
}
