using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;
using ShiftWise.Api.Services;
using Xunit;

namespace ShiftWise.Api.Tests;

public class AssignmentServiceTests
{
    [Fact]
    public async Task AssignAsync_WhenShiftsOverlap_RejectsWithoutSaving()
    {
        // Arrange
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ShiftWiseDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new ShiftWiseDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var employee = new Employee { Name = "Anna" };

        var firstShift = new Shift
        {
            Start = AtHour(8),
            End = AtHour(16)
        };

        var overlappingShift = new Shift
        {
            Start = AtHour(14),
            End = AtHour(22)
        };

        db.AddRange(employee, firstShift, overlappingShift);
        await db.SaveChangesAsync();

        var service = new AssignmentService(db);

        var initialResult = await service.AssignAsync(
            employee.Id,
            firstShift.Id);

        Assert.Equal(
            AssignmentOutcome.Created,
            initialResult.Outcome);

        // Act
        var result = await service.AssignAsync(
            employee.Id,
            overlappingShift.Id);

        // Assert
        Assert.Equal(AssignmentOutcome.Conflict, result.Outcome);
        Assert.Null(result.Assignment);

        db.ChangeTracker.Clear();

        var savedAssignments = await db.ShiftAssignments
            .AsNoTracking()
            .ToListAsync();

        var savedAssignment = Assert.Single(savedAssignments);

        Assert.Equal(employee.Id, savedAssignment.EmployeeId);
        Assert.Equal(firstShift.Id, savedAssignment.ShiftId);
    }

    private static DateTimeOffset AtHour(int hour)
    {
        return new DateTimeOffset(
            2026, 11, 9, hour, 0, 0,
            TimeSpan.FromHours(1));
    }
}