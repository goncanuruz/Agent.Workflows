using Agent.Workflows.Application.Abstractions;
using Agent.Workflows.Application.Agents;
using Agent.Workflows.Application.Workflows;
using Agent.Workflows.Domain.Entities;
using Agent.Workflows.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Agent.Workflows.Application.Steps;

public class SendNotificationStep : IWorkflowStep
{
    private readonly ILogger<SendNotificationStep> _logger;
    private readonly IAgentInvoker _agentInvoker;

    public string Name => "SendNotification";
    public int Order => 3;

    public SendNotificationStep(ILogger<SendNotificationStep> logger, IAgentInvoker agentInvoker)
    {
        _logger = logger;
        _agentInvoker = agentInvoker;
    }

    public async Task ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken)
    {
        _logger.LogInformation("[{StepName}] Sending notification", Name);

        var order = context.Get<Order>("Order");
        if (order is null)
        {
            throw new InvalidOperationException("Order not found in context");
        }

        await _agentInvoker.InvokeAsync<NotificationAgent>(context, cancellationToken);

        _logger.LogInformation("[{StepName}] Notification sent for order {OrderId}", Name, order.Id);
    }
}
