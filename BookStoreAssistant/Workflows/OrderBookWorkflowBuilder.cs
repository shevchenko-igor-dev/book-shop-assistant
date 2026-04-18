using BookStoreAssistant.Workflows.Agents;
using Microsoft.Agents.AI.Workflows;

namespace BookStoreAssistant.Workflows;

public class OrderBookWorkflowBuilder(
    BookRecommendationAgentBuilder recommendationAgentBuilder,
    BookOrderAgentBuilder orderAgentBuilder)
{
    public Workflow Build(string lastAgent)
    {
        var recommendationAgent = recommendationAgentBuilder.Build();
        var orderAgent = orderAgentBuilder.Build();
#pragma warning disable MAAIW001 // AgentWorkflowBuilder handoff APIs are currently marked as evaluation-only.
        return AgentWorkflowBuilder.CreateHandoffBuilderWith(lastAgent switch
            {
                BookRecommendationAgentBuilder.Name => recommendationAgent,
                BookOrderAgentBuilder.Name => orderAgent,
                _ => throw new Exception($"Unknown agent: {lastAgent}")
            })
            .WithHandoff(
                from: recommendationAgent,
                to: orderAgent,
                handoffReason: "The user selected a specific book and is ready to place an order."
            ).WithHandoff(
                from: orderAgent,
                to: recommendationAgent,
                handoffReason: "The user wants to change the book"
            ).Build();
#pragma warning restore MAAIW001

    }
}