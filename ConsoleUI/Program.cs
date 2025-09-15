
using Chatbot;
using Chatbot.Handlers;
using NLU;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// wire dependencies
INluEngine nlu = new RegexNluEngine();
INlgEngine nlg = new TemplateNlgEngine();
IRepository repo = new InMemoryRepository();
IStateStore state = new InMemoryStateStore();

IBot bot = new DialogManager(nlu, nlg, repo, state, new IIntentHandler[]
{
    new GreetHandler(),
    new GetScheduleHandler()
});

var userId = "u1";
Console.WriteLine("Education-bot (console). Type '/exit' to quit.\n");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (input is null) continue;
    if (input.Trim().Equals("/exit", StringComparison.OrdinalIgnoreCase)) break;

    var reply = bot.Respond(userId, input);
    Console.WriteLine(reply);
}

