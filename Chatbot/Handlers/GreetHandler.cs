namespace Chatbot.Handlers;

public class GreetHandler : IIntentHandler
{
    public string IntentName => "Greet";
    public bool CanHandle(NluResult nlu) => nlu.Intent == IntentName;
    public string Handle(string userId, NluResult nlu, IRepository repo, IStateStore state, INlgEngine nlg)
        => nlg.Render("Greet", new { });
}
