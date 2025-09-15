namespace Chatbot.Handlers;

public class GetScheduleHandler : IIntentHandler
{
    public string IntentName => "GetSchedule";
    public bool CanHandle(NluResult nlu) => nlu.Intent == IntentName;

    public string Handle(string userId, NluResult nlu, IRepository repo, IStateStore stateStore, INlgEngine nlg)
    {
        var s = stateStore.Get(userId);

        if (s.Step == DialogStep.Idle) s.Step = DialogStep.AskStudentId;

        if (s.Step == DialogStep.AskStudentId)
        {
            if (string.IsNullOrWhiteSpace(s.StudentId))
            {
                stateStore.Save(userId, s);
                return nlg.Render("NoStudentId", new { });
            }
            s.Step = DialogStep.AskDate;
        }

        if (s.Step == DialogStep.AskDate)
        {
            if (!nlu.Entities.TryGetValue("day", out var dayStr) || !Enum.TryParse<DayOfWeek>(dayStr, out var day))
            {
                stateStore.Save(userId, s);
                return nlg.Render("AskDate", new { });
            }

            s.Day = day;
            var items = repo.GetSchedule(s.StudentId!, day).ToList();
            var itemsText = items.Any()
                ? string.Join(", ", items.Select(i => $"{i.Course} {i.Start}-{i.End} ({i.Room})"))
                : "(empty)";

            s.Step = DialogStep.Confirm;
            stateStore.Save(userId, s);
            return nlg.Render("Confirm", new ConfirmPayload(day, itemsText));
        }

        if (s.Step == DialogStep.Confirm)
        {
            var day = s.Day ?? DayOfWeek.Monday;
            var items = repo.GetSchedule(s.StudentId!, day).ToList();
            s.Step = DialogStep.Done;
            stateStore.Save(userId, s);

            if (!items.Any()) return nlg.Render("NoResults", new { });
            var itemsText = string.Join(", ", items.Select(i => $"{i.Course} {i.Start}-{i.End} ({i.Room})"));
            return nlg.Render("Schedule", new SchedulePayload(day, itemsText));
        }

        s.Step = DialogStep.Idle;
        stateStore.Save(userId, s);
        return "Done.";
    }
}
