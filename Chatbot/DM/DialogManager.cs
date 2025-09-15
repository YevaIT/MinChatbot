using System.Text.RegularExpressions;

namespace Chatbot;

public class DialogManager : IBot
{
    private readonly INluEngine _nlu;
    private readonly INlgEngine _nlg;
    private readonly IRepository _repo;
    private readonly IStateStore _state;
    private readonly List<IIntentHandler> _handlers;

    private static readonly Regex StudentIdRx = new("^s\\w+", RegexOptions.IgnoreCase);

    public DialogManager(
        INluEngine nlu,
        INlgEngine nlg,
        IRepository repo,
        IStateStore state,
        IEnumerable<IIntentHandler> handlers)
    {
        _nlu = nlu;
        _nlg = nlg;
        _repo = repo;
        _state = state;
        _handlers = handlers.ToList();
    }

    public string Respond(string userId, string input)
    {
        input ??= string.Empty;
        var st = _state.Get(userId);

        // Capture studentId when bot is asking for it
        if (st.Step == DialogStep.AskStudentId && StudentIdRx.IsMatch(input.Trim()))
        {
            st.StudentId = input.Trim();
            _state.Save(userId, st);
        }

        // If bot is asking for day, accept short answers like "mon", "sun", "today", "tomorrow"
        if (st.Step == DialogStep.AskDate && !string.IsNullOrWhiteSpace(input))
        {
            var day = TryMapDayOrRelative(input.Trim());
            if (day is not null)
            {
                var injected = new NluResult("GetSchedule", new() { ["day"] = day.Value.ToString() });
                var forcedHandler = _handlers.FirstOrDefault(h => h.IntentName == "GetSchedule");
                return forcedHandler is null
                    ? "I’m not sure what you mean. Try: \"What do I have on Monday?\""
                    : forcedHandler.Handle(userId, injected, _repo, _state, _nlg);
            }
        }

        // Normal NLU flow
        var nlu = _nlu.Parse(input);
        var handler = _handlers.FirstOrDefault(h => h.CanHandle(nlu));

        // If we are mid-flow, keep routing to GetSchedule even if user says "yes/ok"
        if (handler is null && st.Step != DialogStep.Idle)
        {
            nlu = new NluResult("GetSchedule", new());
            handler = _handlers.FirstOrDefault(h => h.IntentName == "GetSchedule");
        }

        if (handler is null)
            return "I’m not sure what you mean. Try: \"What do I have on Monday?\"";

        return handler.Handle(userId, nlu, _repo, _state, _nlg);
    }

    private static DayOfWeek? TryMapDayOrRelative(string s)
    {
        s = s.ToLowerInvariant();
        if (s is "today" or "tmr" or "tomorrow")
        {
            var now = DateTime.Now;
            return s == "today" ? now.DayOfWeek : now.AddDays(1).DayOfWeek;
        }

        return s switch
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
}
