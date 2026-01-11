using Agent.Workflows.Application.Workflows;
using Agent.Workflows.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Agent.Workflows.Application.Agents;

public class NotificationAgent : IAgent
{
    private readonly ILogger<NotificationAgent> _logger;

    public string Name => "NotificationAgent";

    public NotificationAgent(ILogger<NotificationAgent> logger)
    {
        _logger = logger;
    }

    public async Task ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken)
    {
        _logger.LogInformation("[{AgentName}] Executing notification logic", Name);

        var order = context.Get<Order>("Order");
        if (order is null)
        {
            throw new InvalidOperationException("Order not found in context");
        }

        var notificationMessage = $"Order {order.Id} for customer {order.CustomerId} has been processed successfully";

        context.Set("NotificationMessage", notificationMessage);
        context.Set("NotificationSentAt", DateTime.UtcNow);

        _logger.LogInformation("[{AgentName}] Notification sent: {Message}", Name, notificationMessage);

        await Task.CompletedTask;
    }
}
