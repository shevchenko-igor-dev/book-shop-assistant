using BookStoreAssistant.Infrastructure;
using BookStoreAssistant.Workflows.Agents;
using BookStoreAssistant.Workflows.Entities;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookStoreAssistant.Workflows;

public class BookOrderWorkflowRunner(OrderBookWorkflowBuilder builder, IConversationStore conversationStore)
{
    public async Task<string> Run(Guid conversationId, string message, CancellationToken ct)
    {
        var conversation = await conversationStore.GetOrCreateAsync(conversationId);
        var lastAgent = conversation.Messages.LastOrDefault()?.Agent ?? BookRecommendationAgentBuilder.Name;
        conversation.AddMessage(
            lastAgent,
            ChatRole.User,
            new List<AIContent>{new TextContent(message)},
            DateTime.UtcNow
        );
        var initMessagesCount = conversation.Messages.Count;
        var workflow = builder.Build(lastAgent);
        var run = await InProcessExecution.RunAsync(
            workflow,
            input: conversation.Messages.Select(m => new ChatMessage(m.Role, m.Contents)
            {
                AuthorName = m.Agent,
                CreatedAt = m.CreatedAt
            }).ToList(),
            sessionId: conversationId.ToString(),
            cancellationToken: ct);
        
        var outputEvent = run.OutgoingEvents.LastOrDefault(e => e is WorkflowOutputEvent);
        
        if (outputEvent is not WorkflowOutputEvent { Data: List<ChatMessage> { Count: > 0 } messages })
        {
            throw new Exception("Agent output is empty");
        }
        var now = DateTime.UtcNow;
        foreach (var m in messages.Skip(initMessagesCount))
        {
            conversation.AddMessage(m.AuthorName!, m.Role, m.Contents, now);
            now = now.AddMilliseconds(1);
        }
        await conversationStore.SaveChangesAsync();
        return (conversation.Messages.Last().Contents.First() as TextContent)!.Text;
    }
}