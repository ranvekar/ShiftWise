using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;

namespace ShiftWise.Api.Services;

public class AssignmentService
{
    private readonly ShiftWiseDbContext _db;

    public AssignmentService(ShiftWiseDbContext db)
    {
        _db = db;
    }

    public async Task<AssignmentResult> AssignAsync(
        int employeeId,
        int shiftId)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var employeeExists = await _db.Employees
            .AnyAsync(employee => employee.Id == employeeId);

        if (!employeeExists)
        {
            return new(AssignmentOutcome.EmployeeNotFound);
        }

        var shift = await _db.Shifts
            .AsNoTracking()
            .FirstOrDefaultAsync(shift => shift.Id == shiftId);

        if (shift is null)
        {
            return new(AssignmentOutcome.ShiftNotFound);
        }

        var assignedShifts = await (
            from assignment in _db.ShiftAssignments
            join existingShift in _db.Shifts
                on assignment.ShiftId equals existingShift.Id
            where assignment.EmployeeId == employeeId
            select existingShift
        )
        .AsNoTracking()
        .ToListAsync();

        var hasConflict = assignedShifts.Any(existingShift =>
            existingShift.Id == shiftId ||
            ShiftRules.Overlap(existingShift, shift));

        if (hasConflict)
        {
            return new(AssignmentOutcome.Conflict);
        }

        var newAssignment = new ShiftAssignment
        {
            EmployeeId = employeeId,
            ShiftId = shiftId
        };

        _db.ShiftAssignments.Add(newAssignment);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new(
            AssignmentOutcome.Created,
            newAssignment);
    }

    public async Task<List<Employee>?> GetAvailableEmployeesAsync(int shiftId)
    {
        var shift = await _db.Shifts
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == shiftId);

        if (shift is null)
        {
            return null;
        }

        var assignedShifts = await (
            from assignment in _db.ShiftAssignments
            join existingShift in _db.Shifts
                on assignment.ShiftId equals existingShift.Id
            select new
            {
                assignment.EmployeeId,
                Shift = existingShift
            }
        )
        .AsNoTracking()
        .ToListAsync();

        var unavailableEmployeeIds = assignedShifts
            .Where(item =>
                item.Shift.Id == shiftId ||
                ShiftRules.Overlap(item.Shift, shift))
            .Select(item => item.EmployeeId)
            .ToHashSet();

        var employees = await _db.Employees
            .AsNoTracking()
            .OrderBy(employee => employee.Name)
            .ThenBy(employee => employee.Id)
            .ToListAsync();

        return employees
            .Where(employee =>
                !unavailableEmployeeIds.Contains(employee.Id))
            .ToList();
    }
}