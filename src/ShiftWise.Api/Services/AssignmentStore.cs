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

public class AssignmentStore
{
    private readonly EmployeeStore _employees;
    private readonly ShiftStore _shifts;
    private readonly object _lock = new();
    private readonly List<ShiftAssignment> _assignments = [];
    private int _nextId = 1;

    public AssignmentStore(
        EmployeeStore employees,
        ShiftStore shifts)
    {
        _employees = employees;
        _shifts = shifts;
    }

    public ShiftAssignment[] GetForShift(int shiftId)
    {
        lock (_lock)
        {
            return _assignments
                .Where(assignment => assignment.ShiftId == shiftId)
                .ToArray();
        }
    }

    public AssignmentResult Assign(int employeeId, int shiftId)
    {
        lock (_lock)
        {
            if (_employees.GetById(employeeId) is null)
            {
                return new(AssignmentOutcome.EmployeeNotFound);
            }

            var shift = _shifts.GetById(shiftId);

            if (shift is null)
            {
                return new(AssignmentOutcome.ShiftNotFound);
            }

            var hasOverlap = _assignments
                .Where(assignment => assignment.EmployeeId == employeeId)
                .Any(assignment =>
                {
                    var existingShift = _shifts.GetById(assignment.ShiftId);

                    return existingShift is not null &&
                           ShiftRules.Overlap(existingShift, shift);
                });

            if (hasOverlap)
            {
                return new(AssignmentOutcome.Conflict);
            }

            var assignment = new ShiftAssignment
            {
                Id = _nextId++,
                EmployeeId = employeeId,
                ShiftId = shiftId
            };

            _assignments.Add(assignment);

            return new(AssignmentOutcome.Created, assignment);
        }
    }
}