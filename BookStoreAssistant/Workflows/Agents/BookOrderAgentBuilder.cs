using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

namespace BookStoreAssistant.Workflows.Agents;

public class BookOrderAgentBuilder(ChatClient client, IBookOrderService orderService)
{
    public const string Name = "BookOrderAgent";
    public ChatClientAgent Build()
    {
        return client.AsAIAgent(new ChatClientAgentOptions
        {
            Name = Name,
            Description = "Collects order details and places a book order for the selected book.",
            ChatOptions = new()
            {
                Instructions = """
                               You are book shop assistant. You need to help the user to order selected book.
                               Selected BookId is available in prior conversation context after handoff.
                               You need to collect the following information:
                                 - delivery address
                                 - payment method
                               When information is collected you must call OrderBook tool. And respond with order id. 
                               """,
                Tools = [AIFunctionFactory.Create(orderService.Order, "OrderBook")]
            }
        });
    }
}

public record BookOrderRequest(Guid BookId, string DeliveryAddress, string PaymentMethod);

public interface IBookOrderService
{
    [Description("Order book")]
    Task<Guid> Order([Description("Order book request details")]BookOrderRequest request, CancellationToken ct);
}

public class BookOrderService : IBookOrderService
{
    public async Task<Guid> Order(BookOrderRequest request, CancellationToken ct)
    {
        return Guid.NewGuid();
    }
}
