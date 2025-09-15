namespace Chatbot;

public class InMemoryStateStore : IStateStore
{
    private readonly Dictionary<string, ConversationState> _mem = new();

    public ConversationState Get(string userId) =>
        _mem.TryGetValue(userId, out var st) ? st : (_mem[userId] = new ConversationState());

    public void Save(string userId, ConversationState state) => _mem[userId] = state;
}

