namespace ShiftWise.Api.Models;

public class Shift
{
    public int Id { get; set; }
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset End { get; set; }
}