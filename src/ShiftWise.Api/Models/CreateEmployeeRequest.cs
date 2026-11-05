using System.ComponentModel.DataAnnotations;

namespace ShiftWise.Api.Models;

public class CreateEmployeeRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}