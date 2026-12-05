using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;
using ShiftWise.Api.Services;
using Xunit;

namespace ShiftWise.Api.Tests;

public class EmployeeAvailabilityTests
{
    [Theory]
    [InlineData(9, 12, false)]  // Overlaps target shift
    [InlineData(8, 16, false)]  // Same times
    [InlineData(16, 20, true)]  // Starts at target shift's end
    public async Task GetAvailableEmployees_RespectsExistingAssignments(
        int assignedStart,
        int assignedEnd,
        bool expectedAvailable)
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ShiftWiseDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new ShiftWiseDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var assignedEmployee = new Employee { Name = "Anna" };
        var freeEmployee = new Employee { Name = "Ben" };

        var targetShift = new Shift
        {
            Start = AtHour(8),
            End = AtHour(16)
        };

        var existingShift = new Shift
        {
            Start = AtHour(assignedStart),
            End = AtHour(assignedEnd)
        };

        db.AddRange(
            assignedEmployee,
            freeEmployee,
            targetShift,
            existingShift);

        await db.SaveChangesAsync();

        db.ShiftAssignments.Add(new ShiftAssignment
        {
            EmployeeId = assignedEmployee.Id,
            ShiftId = existingShift.Id
        });

        await db.SaveChangesAsync();

        var service = new AssignmentService(db);

        // Act
        var availableEmployees =
            await service.GetAvailableEmployeesAsync(targetShift.Id);

        // Assert
        Assert.NotNull(availableEmployees);

        Assert.Contains(
            availableEmployees,
            employee => employee.Id == freeEmployee.Id);

        Assert.Equal(
            expectedAvailable,
            availableEmployees.Any(
                employee => employee.Id == assignedEmployee.Id));

        Assert.Equal(
            expectedAvailable ? 2 : 1,
            availableEmployees.Count);
    }

    private static DateTimeOffset AtHour(int hour)
    {
        return new DateTimeOffset(
            2026, 12, 7, hour, 0, 0,
            TimeSpan.FromHours(1));
    }

    [Fact]
    public async Task GetAvailableEmployees_WhenShiftDoesNotExist_ReturnsNull()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ShiftWiseDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new ShiftWiseDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new AssignmentService(db);

        var result = await service.GetAvailableEmployeesAsync(999);

        Assert.Null(result);
    }
}