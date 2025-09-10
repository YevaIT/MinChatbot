namespace Chatbot;

public record NluResult(string Intent, Dictionary<string, string> Entities);
public record ScheduleItem(string Course, string Room, TimeOnly Start, TimeOnly End);

public enum DialogStep { Idle, AskStudentId, AskDate, Confirm, Done }

public class ConversationState
{
    public DialogStep Step { get; set; } = DialogStep.Idle;
    public string? StudentId { get; set; }
    public DayOfWeek? Day { get; set; }
}

// NLG payloads
public record ConfirmPayload(DayOfWeek Day, string Items);
public record SchedulePayload(DayOfWeek Day, string Items);
