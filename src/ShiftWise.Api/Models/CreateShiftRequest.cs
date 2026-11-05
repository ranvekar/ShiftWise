using System.ComponentModel.DataAnnotations;

namespace ShiftWise.Api.Models;

public class CreateShiftRequest : IValidatableObject
{
    [Required]
    public DateTimeOffset? Start { get; set; }

    [Required]
    public DateTimeOffset? End { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (Start.HasValue &&
            End.HasValue &&
            End.Value <= Start.Value)
        {
            yield return new ValidationResult(
                "Shift end must be after its start.",
                [nameof(End)]);
        }
    }
}