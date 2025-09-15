namespace Chatbot;

public class InMemoryRepository : IRepository
{
    private readonly Dictionary<(string, DayOfWeek), List<ScheduleItem>> _data = new()
    {
        { ("s123", DayOfWeek.Monday), new() {
            new("Machine Learning", "Auditorium A", new(10,0), new(12,0)),
            new("Linear Algebra",  "Room 204",      new(13,0), new(15,0))
        }},
        { ("s123", DayOfWeek.Tuesday), new() {
            new("Databases", "Room 110", new(9,0), new(11,0))
        }},
        { ("s123", DayOfWeek.Wednesday), new() {
            new("Computer Networks", "Room 305", new(11,0), new(13,0))
        }},
        { ("s123", DayOfWeek.Thursday), new() {
            new("Operating Systems", "Lab 2", new(10,0), new(12,0))
        }},
        { ("s123", DayOfWeek.Friday), new() {
            new("Software Engineering", "Room 101", new(9,0), new(11,0))
        }},
    };

    public IEnumerable<ScheduleItem> GetSchedule(string studentId, DayOfWeek day) =>
        _data.TryGetValue((studentId, day), out var list) ? list : Enumerable.Empty<ScheduleItem>();
}
