using System.ComponentModel.DataAnnotations;

namespace ShiftWise.Api.Models;

public class CreateAssignmentRequest
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }
}