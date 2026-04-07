using Microsoft.Extensions.AI;

namespace BookStoreAssistant.Workflows.Entities;

public sealed class Conversation
{
    public Guid Id { get; private set; }
    public List<ConversationMessage> Messages { get; private set; }

    public Conversation(Guid id, List<ConversationMessage> messages)
    {
        Id = id;
        Messages = messages;
    }

    public void AddMessage(ConversationMessage message)
    {
        Messages.Add(message);
    }
}

public sealed record ConversationMessage(string Agent, ChatRole Role, IList<AIContent> Contents);
