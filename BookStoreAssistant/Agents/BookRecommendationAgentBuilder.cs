using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

namespace BookStoreAssistant.Agents;

public class BookRecommendationAgentBuilder(
    ChatClient client,
    IBookRecommendationService recommendationService,
    IConversationSessionStore sessionStore)
{
    public ChatClientAgent Build()
    {
        return client.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "BookRecommendationAgent",
            Description = "Collects user reading preferences, recommends books",
            ChatOptions = new()
            {
                Instructions = """
                               You are book shop assistant. You need to collect information about person preferences.
                               The information you need to collect one by one:
                                 - genre
                                 - writer
                                 - year.
                               When information is collected you must call SuggestBook tool.
                               You will receive a list of books. Show the list to the user.
                               Ask the user which book they want to order.
                               """,
                Tools = [AIFunctionFactory.Create(recommendationService.SuggestBook, "SuggestBook")],
            }
        });
    }
    
    public async Task<AgentSession> GetSession(AIAgent agent, Guid conversationId, CancellationToken ct)
    {
        return await sessionStore.GetOrCreate(
            conversationId,
            () => agent.CreateSessionAsync(ct).AsTask());
    }
}

public interface IBookRecommendationService
{
    [Description("Fetch recommended books")]
    Task<List<Book>> SuggestBook(
        [Description("Book preferences request details")]BookRecommendationRequest request,
        CancellationToken ct);
}

public class BookRecommendationService : IBookRecommendationService
{
    public async Task<List<Book>> SuggestBook(BookRecommendationRequest request, CancellationToken ct)
    {
        return
        [
            new Book(Guid.NewGuid(), "New Dark Ages: Colony", "Max Kidruk", "Science fiction", 2022),
            new Book(Guid.NewGuid(), "New Dark Ages: Collapse", "Max Kidruk", "Science fiction", 2026),
        ];
    }
}

public record BookRecommendationRequest(string Genre, string Writer, int MinimumYear, int MaximumYear);

public record Book(Guid Id, string Title, string Author, string Genre, int Year);
