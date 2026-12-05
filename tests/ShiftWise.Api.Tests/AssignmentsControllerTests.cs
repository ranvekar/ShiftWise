using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Controllers;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;
using ShiftWise.Api.Services;
using Xunit;

namespace ShiftWise.Api.Tests;

public class AssignmentsControllerTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Delete_OnlyRemovesAssignmentForMatchingShift(
        bool useCorrectShift)
    {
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
            End = AtHour(12)
        };

        var otherShift = new Shift
        {
            Start = AtHour(14),
            End = AtHour(18)
        };

        db.AddRange(employee, firstShift, otherShift);
        await db.SaveChangesAsync();

        var assignment = new ShiftAssignment
        {
            EmployeeId = employee.Id,
            ShiftId = firstShift.Id
        };

        db.ShiftAssignments.Add(assignment);
        await db.SaveChangesAsync();

        var controller = new AssignmentsController(
            new AssignmentService(db),
            db);

        var requestedShiftId = useCorrectShift
            ? firstShift.Id
            : otherShift.Id;

        // Act
        var result = await controller.Delete(
            requestedShiftId,
            assignment.Id);

        // Assert
        if (useCorrectShift)
        {
            Assert.IsType<NoContentResult>(result);
        }
        else
        {
            Assert.IsType<NotFoundObjectResult>(result);
        }

        db.ChangeTracker.Clear();

        var stillExists = await db.ShiftAssignments
            .AnyAsync(item => item.Id == assignment.Id);

        Assert.Equal(!useCorrectShift, stillExists);

        Assert.True(await db.Employees
            .AnyAsync(item => item.Id == employee.Id));

        Assert.Equal(2, await db.Shifts.CountAsync());
    }

    private static DateTimeOffset AtHour(int hour)
    {
        return new DateTimeOffset(
            2026, 12, 7, hour, 0, 0,
            TimeSpan.FromHours(1));
    }
}