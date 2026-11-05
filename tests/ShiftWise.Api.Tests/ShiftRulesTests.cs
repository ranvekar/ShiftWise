using ShiftWise.Api.Models;
using ShiftWise.Api.Services;
using Xunit;

namespace ShiftWise.Api.Tests;

public class ShiftRulesTests
{
    [Theory]
    [InlineData(14, 22, true)]  // Partial overlap
    [InlineData(9, 12, true)]   // Contained within the existing shift
    [InlineData(6, 18, true)]   // Contains the existing shift
    [InlineData(8, 16, true)]   // Identical times
    [InlineData(16, 22, false)] // Starts exactly when the first ends
    [InlineData(6, 8, false)]   // Ends exactly when the first starts
    [InlineData(18, 22, false)] // Entirely after the existing shift
    public void Overlap_ReturnsExpectedResult(
        int startHour,
        int endHour,
        bool expected)
    {
        // Arrange
        var existingShift = new Shift
        {
            Start = AtHour(8),
            End = AtHour(16)
        };

        var candidateShift = new Shift
        {
            Start = AtHour(startHour),
            End = AtHour(endHour)
        };

        // Act
        var actual = ShiftRules.Overlap(existingShift, candidateShift);

        // Assert
        Assert.Equal(expected, actual);
    }

    private static DateTimeOffset AtHour(int hour)
    {
        return new DateTimeOffset(
            2026, 11, 9, hour, 0, 0,
            TimeSpan.FromHours(1));
    }
}