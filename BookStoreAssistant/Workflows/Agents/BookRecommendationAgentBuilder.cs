using System.ComponentModel;
using BookStoreAssistant.Infrastructure;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

namespace BookStoreAssistant.Workflows.Agents;

public class BookRecommendationAgentBuilder(
    ChatClient client,
    IBookRecommendationService recommendationService)
{
    public const string Name = "BookRecommendationAgent";
    public ChatClientAgent Build()
    {
        return client.AsAIAgent(new ChatClientAgentOptions
        {
            Name = Name,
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
                               Ask the user which book they want to order. Use selected book id (in uuid format) to handoff.
                               """,
                Tools = [AIFunctionFactory.Create(recommendationService.SuggestBook, "SuggestBook")],
            }
        });
    }
}

public interface IBookRecommendationService
{
    [Description("Fetch recommended books")]
    Task<List<Book>> SuggestBook(
        [Description("Book preferences request details")]BookRecommendationRequest request,
        CancellationToken ct);
}

public class BookRecommendationService(IVectorBookRepository vectorBooks, IBookRepository books) : IBookRecommendationService
{
    public async Task<List<Book>> SuggestBook(BookRecommendationRequest request, CancellationToken ct)
    {
        var bookIds = await vectorBooks.Query($"Genre: {request.Genre} Writer: {request.Writer} Year: {request.MinimumYear}-{request.MaximumYear}", ct);
        if (!bookIds.Any()) return [];
        var booksResult = await books.GetByIdsAsync(bookIds, ct);
        return booksResult.Select(b => new Book(b.Id, b.Title, b.Author, b.Genre, b.Year)).ToList();
    }
}

public record BookRecommendationRequest(string Genre, string Writer, int MinimumYear, int MaximumYear);

public record Book(Guid Id, string Title, string Author, string Genre, int Year);
