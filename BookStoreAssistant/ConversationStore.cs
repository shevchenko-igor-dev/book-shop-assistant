using BookStoreAssistant.Workflows.Entities;

namespace BookStoreAssistant;

public interface IConversationStore
{
    Conversation GetOrCreateAsync(Guid conversationId);
}

public sealed class InMemoryConversationStore : IConversationStore
{
    private readonly Dictionary<Guid, Conversation> _conversations = new();

    public Conversation GetOrCreateAsync(Guid conversationId)
    {
        if (_conversations.TryGetValue(conversationId, out var existing)) 
            return existing;
        _conversations.Add(conversationId, new Conversation(conversationId, []));
        return _conversations[conversationId];
    }
}
