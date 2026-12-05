using System.Net;
using System.Net.Http.Json;
using ShiftWise.Api.Models;
using Xunit;

namespace ShiftWise.Api.Tests;

public class ScheduleApiTests
{
    [Fact]
    public async Task GetSchedule_ReturnsEmployeeAndShiftDetails()
    {
        using var factory = new ShiftWiseApiFactory();
        using var client = factory.CreateClient();

        var start = new DateTimeOffset(
            2026, 12, 7, 8, 0, 0,
            TimeSpan.FromHours(1));

        var end = start.AddHours(8);

        // Arrange
        var employeeResponse = await client.PostAsJsonAsync(
            "/api/employees",
            new { name = "Anna" });

        Assert.Equal(
            HttpStatusCode.Created,
            employeeResponse.StatusCode);

        var employee = await employeeResponse.Content
            .ReadFromJsonAsync<Employee>();

        Assert.NotNull(employee);

        var shiftResponse = await client.PostAsJsonAsync(
            "/api/shifts",
            new { start, end });

        Assert.Equal(
            HttpStatusCode.Created,
            shiftResponse.StatusCode);

        var shift = await shiftResponse.Content
            .ReadFromJsonAsync<Shift>();

        Assert.NotNull(shift);

        var assignmentResponse = await client.PostAsJsonAsync(
            $"/api/shifts/{shift.Id}/assignments",
            new { employeeId = employee.Id });

        Assert.Equal(
            HttpStatusCode.Created,
            assignmentResponse.StatusCode);

        var assignment = await assignmentResponse.Content
            .ReadFromJsonAsync<ShiftAssignment>();

        Assert.NotNull(assignment);

        // Act
        var response = await client.GetAsync("/api/schedule");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var entries = await response.Content
            .ReadFromJsonAsync<List<ScheduleEntryResponse>>();

        Assert.NotNull(entries);

        var entry = Assert.Single(entries);

        Assert.Equal(assignment.Id, entry.AssignmentId);
        Assert.Equal(employee.Id, entry.EmployeeId);
        Assert.Equal("Anna", entry.EmployeeName);
        Assert.Equal(shift.Id, entry.ShiftId);
        Assert.Equal(start, entry.Start);
        Assert.Equal(end, entry.End);
    }

    [Fact]
    public async Task GetSchedule_WhenEmpty_ReturnsEmptyList()
    {
        using var factory = new ShiftWiseApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/schedule");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var entries = await response.Content
            .ReadFromJsonAsync<List<ScheduleEntryResponse>>();

        Assert.NotNull(entries);
        Assert.Empty(entries);
    }
}