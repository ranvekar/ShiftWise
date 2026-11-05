using Microsoft.AspNetCore.Mvc;
using ShiftWise.Api.Models;
using ShiftWise.Api.Services;

namespace ShiftWise.Api.Controllers;

[ApiController]
[Route("api/shifts/{shiftId:int}/assignments")]
public class AssignmentsController : ControllerBase
{
    private readonly AssignmentStore _assignments;
    private readonly ShiftStore _shifts;

    public AssignmentsController(
        AssignmentStore assignments,
        ShiftStore shifts)
    {
        _assignments = assignments;
        _shifts = shifts;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ShiftAssignment>> GetForShift(int shiftId)
    {
        if (_shifts.GetById(shiftId) is null)
        {
            return NotFound(new { message = "Shift not found." });
        }

        return Ok(_assignments.GetForShift(shiftId));
    }

    [HttpPost]
    public ActionResult<ShiftAssignment> Create(
        int shiftId,
        CreateAssignmentRequest request)
    {
        var result = _assignments.Assign(request.EmployeeId, shiftId);

        return result.Outcome switch
        {
            AssignmentOutcome.EmployeeNotFound =>
                NotFound(new { message = "Employee not found." }),

            AssignmentOutcome.ShiftNotFound =>
                NotFound(new { message = "Shift not found." }),

            AssignmentOutcome.Conflict =>
                Conflict(new
                {
                    message = "Employee already has an overlapping shift."
                }),

            _ => StatusCode(
                StatusCodes.Status201Created,
                result.Assignment)
        };
    }
}