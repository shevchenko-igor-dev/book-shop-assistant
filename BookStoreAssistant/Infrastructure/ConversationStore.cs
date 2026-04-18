using BookStoreAssistant.Workflows.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAssistant.Infrastructure;

public interface IConversationStore
{
    Task<Conversation> GetOrCreateAsync(Guid conversationId);
    Task SaveChangesAsync();
}

public sealed class InMemoryConversationStore : IConversationStore
{
    private readonly Dictionary<Guid, Conversation> _conversations = new();

    public Task<Conversation> GetOrCreateAsync(Guid conversationId)
    {
        if (_conversations.TryGetValue(conversationId, out var existing)) 
            return Task.FromResult(existing);
        _conversations.Add(conversationId, new Conversation(conversationId, []));
        return Task.FromResult(_conversations[conversationId]);
    }
    
    public Task SaveChangesAsync() => Task.CompletedTask;
}

public sealed class DbConversationStore(BookAgentDbContext dbContext) : IConversationStore
{
    private readonly DbSet<Conversation> _entities = dbContext.Conversations;

    public async Task<Conversation> GetOrCreateAsync(Guid conversationId)
    {
        var conversation = await _entities.Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.Id == conversationId);
        if (conversation != null) return conversation;
        conversation = new Conversation(conversationId, []);
        await _entities.AddAsync(conversation);
        await SaveChangesAsync();
        return conversation;
    }
    
    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();
}