using Microsoft.AspNetCore.Mvc;
using ShiftWise.Api.Models;
using ShiftWise.Api.Services;

namespace ShiftWise.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeStore _store;

    public EmployeesController(EmployeeStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Employee>> GetAll()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Employee> GetById(int id)
    {
        var employee = _store.GetById(id);

        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }

    [HttpPost]
    public ActionResult<Employee> Create(CreateEmployeeRequest request)
    {
        var employee = _store.Add(request.Name);

        return CreatedAtAction(
            nameof(GetById),
            new { id = employee.Id },
            employee);
    }
}