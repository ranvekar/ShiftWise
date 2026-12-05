using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;

namespace ShiftWise.Api.Controllers;

[ApiController]
[Route("api/schedule")]
public class ScheduleController : ControllerBase
{
    private readonly ShiftWiseDbContext _db;

    public ScheduleController(ShiftWiseDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduleEntryResponse>>> Get()
    {
        var entries = await (
            from assignment in _db.ShiftAssignments.AsNoTracking()
            join employee in _db.Employees
                on assignment.EmployeeId equals employee.Id
            join shift in _db.Shifts
                on assignment.ShiftId equals shift.Id
            select new ScheduleEntryResponse(
                assignment.Id,
                employee.Id,
                employee.Name,
                shift.Id,
                shift.Start,
                shift.End)
        ).ToListAsync();

        var orderedEntries = entries
            .OrderBy(entry => entry.Start)
            .ThenBy(entry => entry.EmployeeName)
            .ThenBy(entry => entry.AssignmentId)
            .ToList();

        return Ok(orderedEntries);
    }
}