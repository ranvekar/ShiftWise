using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;
using Xunit;

namespace ShiftWise.Api.Tests;

public class ScheduleFilterApiTests
{
    [Theory]
    [InlineData(6, 10, true)]   // Overlaps the beginning
    [InlineData(14, 18, true)]  // Overlaps the end
    [InlineData(9, 12, true)]   // Entirely inside
    [InlineData(6, 18, true)]   // Contains the requested interval
    [InlineData(6, 8, false)]   // Ends exactly at the beginning
    [InlineData(16, 20, false)] // Starts exactly at the end
    public async Task GetSchedule_FiltersByOverlap(
        int startHour,
        int endHour,
        bool expectedIncluded)
    {
        using var factory = new ShiftWiseApiFactory();
        using var client = factory.CreateClient();

        // Arrange: save an assignment in the isolated test database.
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<ShiftWiseDbContext>();

            var employee = new Employee { Name = "Anna" };

            var shift = new Shift
            {
                Start = AtHour(startHour),
                End = AtHour(endHour)
            };

            db.AddRange(employee, shift);
            await db.SaveChangesAsync();

            db.ShiftAssignments.Add(new ShiftAssignment
            {
                EmployeeId = employee.Id,
                ShiftId = shift.Id
            });

            await db.SaveChangesAsync();
        }

        // Act: request 08:00–16:00.
        var from = Uri.EscapeDataString(AtHour(8).ToString("O"));
        var to = Uri.EscapeDataString(AtHour(16).ToString("O"));

        var response = await client.GetAsync(
            $"/api/schedule?from={from}&to={to}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var entries = await response.Content
            .ReadFromJsonAsync<List<ScheduleEntryResponse>>();

        Assert.NotNull(entries);

        if (expectedIncluded)
        {
            var entry = Assert.Single(entries);

            Assert.Equal("Anna", entry.EmployeeName);
            Assert.Equal(AtHour(startHour), entry.Start);
            Assert.Equal(AtHour(endHour), entry.End);
        }
        else
        {
            Assert.Empty(entries);
        }
    }

    [Theory]
    [InlineData("?from=2026-12-07T08:00:00Z")]
    [InlineData("?to=2026-12-07T16:00:00Z")]
    [InlineData(
        "?from=2026-12-07T08:00:00Z&to=2026-12-07T08:00:00Z")]
    [InlineData(
        "?from=2026-12-07T16:00:00Z&to=2026-12-07T08:00:00Z")]
    [InlineData("?from=invalid&to=2026-12-07T16:00:00Z")]
    public async Task GetSchedule_WhenRangeIsInvalid_ReturnsBadRequest(
        string query)
    {
        using var factory = new ShiftWiseApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/schedule" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static DateTimeOffset AtHour(int hour)
    {
        return new DateTimeOffset(
            2026, 12, 7, hour, 0, 0,
            TimeSpan.FromHours(1));
    }
}