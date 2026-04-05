using Microsoft.Agents.AI;

namespace BookStoreAssistant;

public interface IConversationSessionStore
{
    Task<AgentSession> GetOrCreate(Guid conversationId, Func<Task<AgentSession>> factory);
}

public class InMemoryConversationSessionStore : IConversationSessionStore
{
    private readonly Dictionary<Guid, AgentSession> _sessions = new();

    public async Task<AgentSession> GetOrCreate(
        Guid conversationId,
        Func<Task<AgentSession>> factory)
    {
        if (_sessions.TryGetValue(conversationId, out var existing)) 
            return existing;

        var created = await factory();

        _sessions.Add(conversationId, created);

        return _sessions[conversationId];
    }
}