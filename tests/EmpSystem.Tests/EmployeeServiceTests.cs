using System.IO;
using EmpSystem.Services;
using EmpSystem.Models;
using MiniExcelLibs;
using Xunit;

namespace EmpSystem.Tests;

public class EmployeeServiceTests
{
    private readonly EmployeeService _service;

    public EmployeeServiceTests()
    {
        _service = new EmployeeService();
    }

    [Fact]
    public void GetAllEmployees_ShouldReturnPreSeededEmployees()
    {
        var employees = _service.GetAllEmployees();
        Assert.NotNull(employees);
        Assert.NotEmpty(employees);
    }

    [Fact]
    public void Register_WithValidInputs_ShouldReturnSuccess()
    {
        var uniqueId = $"EMP-{Random.Shared.Next(500, 999)}";
        var uniqueEmail = $"john.doe.{Guid.NewGuid():N}@test.com";

        var result = _service.Register("John Doe", uniqueId, uniqueEmail, "Engineering", "Software Engineer");

        Assert.Equal("Success: Registration Successful", result);
        var created = _service.GetEmployeeById(uniqueId);
        Assert.NotNull(created);
        Assert.Equal("John Doe", created.FullName);
    }

    [Theory]
    [InlineData("", "EMP-900", "test@domain.com", "IT", "Developer", "Failed: Full Name is required")]
    [InlineData("Alice", "", "test@domain.com", "IT", "Developer", "Failed: Employee ID is required")]
    [InlineData("Alice", "INVALID_ID", "test@domain.com", "IT", "Developer", "Failed: Employee ID must match EMP-xxx format")]
    [InlineData("Alice", "EMP-901", "", "IT", "Developer", "Failed: Email is required")]
    [InlineData("Alice", "EMP-901", "not-an-email", "IT", "Developer", "Failed: Invalid email address format")]
    [InlineData("Alice", "EMP-901", "test@domain.com", "", "Developer", "Failed: Department is required")]
    [InlineData("Alice", "EMP-901", "test@domain.com", "IT", "", "Failed: Position is required")]
    public void Register_WithInvalidInputs_ShouldReturnAppropriateFailure(
        string name, string empId, string email, string dept, string position, string expectedError)
    {
        var result = _service.Register(name, empId, email, dept, position);
        Assert.Equal(expectedError, result);
    }

    [Fact]
    public void Register_WithDuplicateEmployeeId_ShouldFail()
    {
        var uniqueId = $"EMP-{Random.Shared.Next(1000, 1999)}";
        var email1 = $"user1.{Guid.NewGuid():N}@domain.com";
        var email2 = $"user2.{Guid.NewGuid():N}@domain.com";

        var res1 = _service.Register("First User", uniqueId, email1, "IT", "Admin");
        Assert.Equal("Success: Registration Successful", res1);

        var res2 = _service.Register("Second User", uniqueId, email2, "IT", "Admin");
        Assert.Contains("already exists", res2);
    }

    [Fact]
    public void Register_WithDuplicateEmail_ShouldFail()
    {
        var id1 = $"EMP-{Random.Shared.Next(2000, 2999)}";
        var id2 = $"EMP-{Random.Shared.Next(3000, 3999)}";
        var duplicateEmail = $"duplicate.{Guid.NewGuid():N}@domain.com";

        var res1 = _service.Register("First User", id1, duplicateEmail, "IT", "Admin");
        Assert.Equal("Success: Registration Successful", res1);

        var res2 = _service.Register("Second User", id2, duplicateEmail, "HR", "Recruiter");
        Assert.Contains("already registered", res2);
    }

    [Fact]
    public void Generate_ExcelTestSuite_File()
    {
        var testCases = new[]
        {
            new { TestID = "TC-01", Method = "Register", Inputs = "fullName=Peter Parker; employeeId=EMP-201; email=peter.parker@dailybugle.com; department=Photography; position=Photojournalist", Expected = "Success: Registration Successful" },
            new { TestID = "TC-02", Method = "Register", Inputs = "fullName=Clark Kent; employeeId=EMP-202; email=clark.kent@dailyplanet.com; department=Editorial; position=Senior Reporter", Expected = "Success: Registration Successful" },
            new { TestID = "TC-03", Method = "Register", Inputs = "fullName=; employeeId=EMP-203; email=bruce.banner@gamma.org; department=Research; position=Biophysicist", Expected = "Failed: Full Name is required" },
            new { TestID = "TC-04", Method = "Register", Inputs = "fullName=Diana Prince; employeeId=; email=diana@themyscira.gov; department=Diplomacy; position=Ambassador", Expected = "Failed: Employee ID is required" },
            new { TestID = "TC-05", Method = "Register", Inputs = "fullName=Barry Allen; employeeId=FAST123; email=barry.allen@ccpd.gov; department=Forensics; position=Scientist", Expected = "Failed: Employee ID must match EMP-xxx format" },
            new { TestID = "TC-06", Method = "Register", Inputs = "fullName=Hal Jordan; employeeId=EMP-206; email=; department=Aviation; position=Test Pilot", Expected = "Failed: Email is required" },
            new { TestID = "TC-07", Method = "Register", Inputs = "fullName=Arthur Curry; employeeId=EMP-207; email=invalid-email-address; department=Marine; position=Oceanographer", Expected = "Failed: Invalid email address format" },
            new { TestID = "TC-08", Method = "Register", Inputs = "fullName=Victor Stone; employeeId=EMP-208; email=victor.stone@star.org; department=; position=Systems Engineer", Expected = "Failed: Department is required" },
            new { TestID = "TC-09", Method = "Register", Inputs = "fullName=Natasha Romanoff; employeeId=EMP-209; email=natasha@shield.gov; department=Intelligence; position=", Expected = "Failed: Position is required" },
            new { TestID = "TC-10", Method = "Register", Inputs = "fullName=Duplicate Test; employeeId=EMP-101; email=new.email@test.com; department=Engineering; position=Developer", Expected = "Failed: Employee ID 'EMP-101' already exists" },
            new { TestID = "TC-11", Method = "Register", Inputs = "fullName=Duplicate Email; employeeId=EMP-211; email=tony.stark@starkenterprises.com; department=Engineering; position=Developer", Expected = "Failed: Email 'tony.stark@starkenterprises.com' is already registered" }
        };

        var outputDir = @"E:\EMP System Folder\test-suites";
        Directory.CreateDirectory(outputDir);
        var outputPath = Path.Combine(outputDir, "employee-test-suite.xlsx");
        MiniExcel.SaveAs(outputPath, testCases, overwriteFile: true);
        Assert.True(File.Exists(outputPath));
    }
}
