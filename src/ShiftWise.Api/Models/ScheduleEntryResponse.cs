namespace ShiftWise.Api.Models;

public record ScheduleEntryResponse(
    int AssignmentId,
    int EmployeeId,
    string EmployeeName,
    int ShiftId,
    DateTimeOffset Start,
    DateTimeOffset End);