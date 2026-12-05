using System.Net;
using System.Net.Http.Json;
using ShiftWise.Api.Models;
using Xunit;

namespace ShiftWise.Api.Tests;

public class EmployeeApiTests
{
    [Fact]
    public async Task CreateEmployee_CanBeRetrievedThroughLocationHeader()
    {
        using var factory = new ShiftWiseApiFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/api/employees",
            new { name = "Anna" });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);

        var getResponse = await client.GetAsync(
            createResponse.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var employee = await getResponse.Content
            .ReadFromJsonAsync<Employee>();

        Assert.NotNull(employee);
        Assert.True(employee.Id > 0);
        Assert.Equal("Anna", employee.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateEmployee_WhenNameIsBlank_ReturnsBadRequest(
        string name)
    {
        using var factory = new ShiftWiseApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/employees",
            new { name });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var employees = await client
            .GetFromJsonAsync<List<Employee>>("/api/employees");

        Assert.NotNull(employees);
        Assert.Empty(employees);
    }
}