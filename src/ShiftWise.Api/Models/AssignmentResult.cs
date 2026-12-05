using ShiftWise.Api.Models;

namespace ShiftWise.Api.Services;

public enum AssignmentOutcome
{
    Created,
    EmployeeNotFound,
    ShiftNotFound,
    Conflict
}

public record AssignmentResult(
    AssignmentOutcome Outcome,
    ShiftAssignment? Assignment = null);