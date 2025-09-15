using System.Text.RegularExpressions;
using Chatbot;


namespace NLU;

public class RegexNluEngine : INluEngine
{
    private static readonly Regex Greet = new(@"\b(hi|hello|hey)\b", RegexOptions.IgnoreCase);

    private static readonly Regex Schedule = new(
        "(what do i have|schedule|classes|lessons)\\s*(on)?\\s*" +
        "(monday|tuesday|wednesday|thursday|friday|saturday|sunday|" +
        "mon|tue|wed|thu|fri|sat|sun)?",
        RegexOptions.IgnoreCase);

    // NEW: accept just a day word (full or short), like "mon" / "sunday"
    private static readonly Regex DayOnly = new(
        @"^\s*(monday|tuesday|wednesday|thursday|friday|saturday|sunday|mon|tue|wed|thu|fri|sat|sun)\s*$",
        RegexOptions.IgnoreCase);

    // (optional) today/tomorrow
    private static readonly Regex TodayTomorrow = new(@"^\s*(today|tomorrow)\s*$", RegexOptions.IgnoreCase);

    public NluResult Parse(string input)
    {
        input ??= string.Empty;

        if (Greet.IsMatch(input)) return new("Greet", new());

        var m = Schedule.Match(input);
        if (m.Success)
        {
            var dayRaw = m.Groups[3].Value.ToLowerInvariant();
            var day = MapDay(dayRaw);
            var ent = new Dictionary<string, string>();
            if (day is not null) ent["day"] = day.Value.ToString();
            return new("GetSchedule", ent);
        }

        // NEW: day-only fallback
        if (DayOnly.IsMatch(input))
        {
            var day = MapDay(input.Trim().ToLowerInvariant());
            if (day is not null)
                return new("GetSchedule", new() { ["day"] = day.Value.ToString() });
        }

        // (optional) map today/tomorrow
        if (TodayTomorrow.IsMatch(input))
        {
            var now = DateTime.Now; // or inject clock if needed
            var day = input.Trim().Equals("today", StringComparison.OrdinalIgnoreCase)
                ? now.DayOfWeek
                : now.AddDays(1).DayOfWeek;
            return new("GetSchedule", new() { ["day"] = day.ToString() });
        }

        return new("Unknown", new());
    }

    private static DayOfWeek? MapDay(string s) => s switch
    {
        "monday" or "mon" => DayOfWeek.Monday,
        "tuesday" or "tue" => DayOfWeek.Tuesday,
        "wednesday" or "wed" => DayOfWeek.Wednesday,
        "thursday" or "thu" => DayOfWeek.Thursday,
        "friday" or "fri" => DayOfWeek.Friday,
        "saturday" or "sat" => DayOfWeek.Saturday,
        "sunday" or "sun" => DayOfWeek.Sunday,
        _ => null
    };
}
