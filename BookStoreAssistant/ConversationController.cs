using BookStoreAssistant.Agents;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAssistant;

public class ConversationController(BookRecommendationAgentBuilder builder) : ControllerBase
{
    [HttpPost("")]
    [ProducesResponseType<Guid>(200)]
    public async Task<ActionResult<Guid>> CreateConversation(CancellationToken ct)
    {
        return Ok(Guid.NewGuid());
    }
    
    [HttpPost("{conversationId:guid}")]
    public async Task<ActionResult<string>> ContinueConversation(
        [FromRoute]Guid conversationId,
        string message,
        CancellationToken ct
    )
    {
        var agent = builder.Build();
        var result = await agent.RunAsync(
            message: message,
            session: await builder.GetSession(agent, conversationId, ct),
            cancellationToken: ct);
        return Ok(result.Text);
    }
}