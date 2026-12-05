using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;
using ShiftWise.Api.Services;

namespace ShiftWise.Api.Controllers;

[ApiController]
[Route("api/shifts/{shiftId:int}/assignments")]
public class AssignmentsController : ControllerBase
{
    private readonly AssignmentService _service;
    private readonly ShiftWiseDbContext _db;

    public AssignmentsController(
        AssignmentService service,
        ShiftWiseDbContext db)
    {
        _service = service;
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShiftAssignment>>>
        GetForShift(int shiftId)
    {
        var shiftExists = await _db.Shifts
            .AnyAsync(shift => shift.Id == shiftId);

        if (!shiftExists)
        {
            return NotFound(new { message = "Shift not found." });
        }

        var assignments = await _db.ShiftAssignments
            .AsNoTracking()
            .Where(assignment => assignment.ShiftId == shiftId)
            .OrderBy(assignment => assignment.Id)
            .ToListAsync();

        return Ok(assignments);
    }

    [HttpPost]
    public async Task<ActionResult<ShiftAssignment>> Create(
        int shiftId,
        CreateAssignmentRequest request)
    {
        var result = await _service.AssignAsync(
            request.EmployeeId,
            shiftId);

        return result.Outcome switch
        {
            AssignmentOutcome.Created =>
                StatusCode(
                    StatusCodes.Status201Created,
                    result.Assignment),

            AssignmentOutcome.EmployeeNotFound =>
                NotFound(new { message = "Employee not found." }),

            AssignmentOutcome.ShiftNotFound =>
                NotFound(new { message = "Shift not found." }),

            AssignmentOutcome.Conflict =>
                Conflict(new
                {
                    message =
                        "Employee is already assigned to this shift " +
                        "or has an overlapping shift."
                }),

            _ => throw new InvalidOperationException(
                "Unexpected assignment outcome.")
        };
    }

    [HttpDelete("{assignmentId:int}")]
    public async Task<IActionResult> Delete(
        int shiftId,
        int assignmentId)
    {
        var assignment = await _db.ShiftAssignments
            .FirstOrDefaultAsync(assignment =>
                assignment.Id == assignmentId &&
                assignment.ShiftId == shiftId);

        if (assignment is null)
        {
            return NotFound(new
            {
                message = "Assignment not found for this shift."
            });
        }

        _db.ShiftAssignments.Remove(assignment);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("/api/shifts/{shiftId:int}/available-employees")]
    public async Task<ActionResult<IEnumerable<Employee>>>
        GetAvailableEmployees(int shiftId)
    {
        var employees = await _service
            .GetAvailableEmployeesAsync(shiftId);

        if (employees is null)
        {
            return NotFound(new { message = "Shift not found." });
        }

        return Ok(employees);
    }
}