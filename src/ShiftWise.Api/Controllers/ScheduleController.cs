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
    public async Task<ActionResult<IEnumerable<ScheduleEntryResponse>>> Get(
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to)
    {
        if (from.HasValue != to.HasValue)
        {
            return BadRequest(new
            {
                message = "Provide both 'from' and 'to', or neither."
            });
        }

        if (from.HasValue && to.HasValue && to.Value <= from.Value)
        {
            return BadRequest(new
            {
                message = "'to' must be after 'from'."
            });
        }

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

        IEnumerable<ScheduleEntryResponse> filteredEntries = entries;

        if (from.HasValue && to.HasValue)
        {
            filteredEntries = filteredEntries.Where(entry =>
                entry.Start < to.Value &&
                from.Value < entry.End);
        }

        var orderedEntries = filteredEntries
            .OrderBy(entry => entry.Start)
            .ThenBy(entry => entry.EmployeeName)
            .ThenBy(entry => entry.AssignmentId)
            .ToList();

        return Ok(orderedEntries);
    }
}