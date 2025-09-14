using Microsoft.AspNetCore.Mvc;
using EmployeeApi.Models;

namespace EmployeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private static readonly List<Employee> Employees = new()
    {
        new Employee(1, "Alice", "Engineering","alice@example.com"),
        new Employee(2, "Bob", "Sales","bob@example.com"),
        new Employee(3, "Charlie", "HR","charlie@example.com"),
        new Employee(4, "David", "Engineering","david@example.com"),
        new Employee(5, "Eve", "Sales","eve@example.com"),
        new Employee(6, "Frank", "Engineering","frank@example.com"),
    };

    [HttpGet]
    public ActionResult<IEnumerable<Employee>> Get()
    {
        return Ok(Employees);
    }

    [HttpGet("{id}")]
    public ActionResult<Employee?> GetById(int id)
    {
        var employee = Employees.FirstOrDefault(e => e.Id == id);
        System.Console.WriteLine(employee);
        return employee is not null ? Ok(employee) : NotFound();
    }

    [HttpPost]
    public void Post([FromBody] Employee employee)
    {
        if (employee is null)
        {
            throw new ArgumentNullException(nameof(employee));
        }

        Employees.Add(employee);
        System.Console.WriteLine($"Added: {employee}");
    }
}
