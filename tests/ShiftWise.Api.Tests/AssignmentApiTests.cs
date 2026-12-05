using System.Net;
using System.Net.Http.Json;
using ShiftWise.Api.Models;
using Xunit;

namespace ShiftWise.Api.Tests;

public class AssignmentApiTests
{
    [Fact]
    public async Task AssignEmployee_WhenShiftsOverlap_ReturnsConflict()
    {
        using var factory = new ShiftWiseApiFactory();
        using var client = factory.CreateClient();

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

        var firstShiftResponse = await client.PostAsJsonAsync(
            "/api/shifts",
            new
            {
                start = AtHour(8),
                end = AtHour(16)
            });

        Assert.Equal(
            HttpStatusCode.Created,
            firstShiftResponse.StatusCode);

        var firstShift = await firstShiftResponse.Content
            .ReadFromJsonAsync<Shift>();

        Assert.NotNull(firstShift);

        var secondShiftResponse = await client.PostAsJsonAsync(
            "/api/shifts",
            new
            {
                start = AtHour(14),
                end = AtHour(22)
            });

        Assert.Equal(
            HttpStatusCode.Created,
            secondShiftResponse.StatusCode);

        var secondShift = await secondShiftResponse.Content
            .ReadFromJsonAsync<Shift>();

        Assert.NotNull(secondShift);

        var initialAssignment = await client.PostAsJsonAsync(
            $"/api/shifts/{firstShift.Id}/assignments",
            new { employeeId = employee.Id });

        Assert.Equal(
            HttpStatusCode.Created,
            initialAssignment.StatusCode);

        // Act
        var conflictingAssignment = await client.PostAsJsonAsync(
            $"/api/shifts/{secondShift.Id}/assignments",
            new { employeeId = employee.Id });

        // Assert
        Assert.Equal(
            HttpStatusCode.Conflict,
            conflictingAssignment.StatusCode);

        var rejectedShiftAssignments = await client
            .GetFromJsonAsync<List<ShiftAssignment>>(
                $"/api/shifts/{secondShift.Id}/assignments");

        Assert.NotNull(rejectedShiftAssignments);
        Assert.Empty(rejectedShiftAssignments);

        var originalAssignments = await client
            .GetFromJsonAsync<List<ShiftAssignment>>(
                $"/api/shifts/{firstShift.Id}/assignments");

        Assert.NotNull(originalAssignments);

        var savedAssignment = Assert.Single(originalAssignments);
        Assert.Equal(employee.Id, savedAssignment.EmployeeId);
    }

    private static DateTimeOffset AtHour(int hour)
    {
        return new DateTimeOffset(
            2026, 12, 7, hour, 0, 0,
            TimeSpan.FromHours(1));
    }
}