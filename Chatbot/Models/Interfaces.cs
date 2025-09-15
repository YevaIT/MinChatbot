namespace Chatbot;

public interface IBot
{
    string Respond(string userId, string input);
}

public interface INluEngine
{
    NluResult Parse(string input);
}

public interface IIntentHandler
{
    string IntentName { get; }
    bool CanHandle(NluResult nlu);
    string Handle(string userId, NluResult nlu, IRepository repo, IStateStore state, INlgEngine nlg);
}

public interface INlgEngine
{
    string Render(string templateKey, object payload);
}

public interface IRepository
{
    IEnumerable<ScheduleItem> GetSchedule(string studentId, DayOfWeek day);
}

public interface IStateStore
{
    ConversationState Get(string userId);
    void Save(string userId, ConversationState state);
}
