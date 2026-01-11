using Agent.Workflows.Application.Workflows;
using Agent.Workflows.Domain.Entities;
using Agent.Workflows.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Agent.Workflows.Application.Agents;

public class OrderAgent : IAgent
{
    private readonly ILogger<OrderAgent> _logger;

    public string Name => "OrderAgent";

    public OrderAgent(ILogger<OrderAgent> logger)
    {
        _logger = logger;
    }

    public async Task ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken)
    {
        _logger.LogInformation("[{AgentName}] Executing order processing logic", Name);

        var order = context.Get<Order>("Order");
        if (order is null)
        {
            throw new InvalidOperationException("Order not found in context");
        }

        order.UpdatedAt = DateTime.UtcNow;
        order.Status = OrderStatus.Completed;

        context.Set("Order", order);
        context.Set("OrderAgentExecuted", true);

        _logger.LogInformation("[{AgentName}] Order {OrderId} marked as completed", Name, order.Id);

        await Task.CompletedTask;
    }
}
