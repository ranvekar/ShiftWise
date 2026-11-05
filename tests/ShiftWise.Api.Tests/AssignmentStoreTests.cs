using ShiftWise.Api.Services;
using Xunit;

namespace ShiftWise.Api.Tests;

public class AssignmentStoreTests
{
    [Fact]
    public void Assign_WhenShiftsOverlap_RejectsWithoutSaving()
    {
        // Arrange
        var employees = new EmployeeStore();
        var shifts = new ShiftStore();
        var assignments = new AssignmentStore(employees, shifts);

        var firstShift = shifts.Add(AtHour(8), AtHour(16));
        var overlappingShift = shifts.Add(AtHour(14), AtHour(22));

        var initialResult = assignments.Assign(1, firstShift.Id);
        Assert.Equal(AssignmentOutcome.Created, initialResult.Outcome);

        // Act
        var result = assignments.Assign(1, overlappingShift.Id);

        // Assert
        Assert.Equal(AssignmentOutcome.Conflict, result.Outcome);
        Assert.Null(result.Assignment);

        Assert.Empty(assignments.GetForShift(overlappingShift.Id));

        var savedAssignment = Assert.Single(
            assignments.GetForShift(firstShift.Id));

        Assert.Equal(1, savedAssignment.EmployeeId);
    }

    private static DateTimeOffset AtHour(int hour)
    {
        return new DateTimeOffset(
            2026, 11, 9, hour, 0, 0,
            TimeSpan.FromHours(1));
    }
}