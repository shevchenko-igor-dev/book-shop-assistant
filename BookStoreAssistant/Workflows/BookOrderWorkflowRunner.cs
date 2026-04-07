using BookStoreAssistant.Workflows.Entities;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookStoreAssistant.Workflows;

public class BookOrderWorkflowRunner(OrderBookWorkflowBuilder builder, IConversationStore conversationStore)
{
    public async Task<string> Run(Guid conversationId, string message, CancellationToken ct)
    {
        var workflow = builder.Build();
        var conversation = conversationStore.GetOrCreateAsync(conversationId);
        conversation.AddMessage(new ConversationMessage(
            conversation.Messages.LastOrDefault()?.Agent ?? workflow.StartExecutorId,
            ChatRole.User,
            new List<AIContent>{new TextContent(message)}
        ));
        var initMessagesCount = conversation.Messages.Count;

        var run = await InProcessExecution.RunAsync(
            workflow,
            input: conversation.Messages.Select(m => new ChatMessage(m.Role, m.Contents)).ToList(),
            sessionId: conversationId.ToString(),
            cancellationToken: ct);
        
        var outputEvent = run.OutgoingEvents.LastOrDefault(e => e is WorkflowOutputEvent);
        
        if (outputEvent is not WorkflowOutputEvent { Data: List<ChatMessage> { Count: > 0 } messages } @event)
        {
            throw new Exception("Agent output is empty");
        }
        var executorId = @event.ExecutorId;
        foreach (var m in messages.Skip(initMessagesCount))
        {
            conversation.AddMessage(new ConversationMessage(executorId, m.Role, m.Contents));
        }
        return (conversation.Messages.Last().Contents.First() as TextContent)!.Text;
    }
}