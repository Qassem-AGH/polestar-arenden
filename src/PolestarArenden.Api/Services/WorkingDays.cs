namespace PolestarArenden.Api.Services;

// Räknar tid i arbetsdagar. Lördag och söndag räknas inte.
// Helgdagar räknas inte bort. Det är en förenkling.
public static class WorkingDays
{
    public static double Between(DateTime start, DateTime end)
    {
        if (end <= start)
            return 0;

        double days = 0;
        var current = start;

        // Gå dag för dag och lägg bara till tiden som ligger på vardagar.
        while (current < end)
        {
            var nextMidnight = current.Date.AddDays(1);
            var stop = end < nextMidnight ? end : nextMidnight;

            if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
                days += (stop - current).TotalDays;

            current = stop;
        }

        return days;
    }
}