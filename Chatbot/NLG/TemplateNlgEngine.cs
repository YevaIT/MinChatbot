namespace Chatbot;

public class TemplateNlgEngine : INlgEngine
{
    public string Render(string templateKey, object payload) => templateKey switch
    {
        "Greet" => "Hello! 👋 How can I help with your studies? (e.g. \"What do I have on Monday?\")",
        "NoStudentId" => "Please provide your studentId (e.g. s123).",
        "AskDate" => "Which day do you want to see the schedule for? (Mon–Sun)",
        "NoResults" => "No classes found for that day.",
        "Confirm" => payload is ConfirmPayload c ? $"Check: {c.Day}: {c.Items} — correct? (yes/no)" : "Confirm?",
        "Schedule" => payload is SchedulePayload s ? $"{s.Day}: {s.Items}" : "",
        _ => "Sorry, I’m still learning 🙂"
    };
}
