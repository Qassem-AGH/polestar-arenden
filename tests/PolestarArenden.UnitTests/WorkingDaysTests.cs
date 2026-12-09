using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

// Veckan 7–14 december 2026: måndag 7, fredag 11, lördag 12, söndag 13, måndag 14.
public class WorkingDaysTests
{
    [Fact]
    public void Between_SameWeekday_CountsPartOfDay()
    {
        var start = new DateTime(2026, 12, 7, 8, 0, 0);   // måndag 08:00
        var end = new DateTime(2026, 12, 7, 20, 0, 0);    // måndag 20:00

        var days = WorkingDays.Between(start, end);

        Assert.Equal(0.5, days, 3);
    }

    [Fact]
    public void Between_OverWeekend_SkipsSaturdayAndSunday()
    {
        var start = new DateTime(2026, 12, 11, 12, 0, 0); // fredag 12:00
        var end = new DateTime(2026, 12, 14, 12, 0, 0);   // måndag 12:00

        var days = WorkingDays.Between(start, end);

        Assert.Equal(1.0, days, 3);
    }

    [Fact]
    public void Between_OnlyWeekend_ReturnsZero()
    {
        var start = new DateTime(2026, 12, 12, 10, 0, 0); // lördag 10:00
        var end = new DateTime(2026, 12, 13, 18, 0, 0);   // söndag 18:00

        var days = WorkingDays.Between(start, end);

        Assert.Equal(0.0, days, 3);
    }

    [Fact]
    public void Between_EndBeforeStart_ReturnsZero()
    {
        var start = new DateTime(2026, 12, 8, 12, 0, 0);
        var end = new DateTime(2026, 12, 7, 12, 0, 0);

        var days = WorkingDays.Between(start, end);

        Assert.Equal(0.0, days, 3);
    }
}