using ShiftWise.Api.Models;

namespace ShiftWise.Api.Services;

public static class ShiftRules
{
    public static bool Overlap(Shift first, Shift second)
    {
        return first.Start < second.End &&
               second.Start < first.End;
    }
}