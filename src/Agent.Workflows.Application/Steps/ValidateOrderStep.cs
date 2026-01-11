using Agent.Workflows.Application.Workflows;
using Agent.Workflows.Domain.Entities;
using Agent.Workflows.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Agent.Workflows.Application.Steps;

public class ValidateOrderStep : IWorkflowStep
{
    private readonly ILogger<ValidateOrderStep> _logger;

    public string Name => "ValidateOrder";
    public int Order => 1;

    public ValidateOrderStep(ILogger<ValidateOrderStep> logger)
    {
        _logger = logger;
    }

    public async Task ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken)
    {
        _logger.LogInformation("[{StepName}] Validating order", Name);

        var order = context.Get<Order>("Order");
        if (order is null)
        {
            throw new InvalidOperationException("Order not found in context");
        }

        if (order.TotalAmount <= 0)
        {
            throw new InvalidOperationException("Order total amount must be greater than zero");
        }

        if (!order.Items.Any())
        {
            throw new InvalidOperationException("Order must contain at least one item");
        }

        context.Set("ValidationResult", "Success");

        _logger.LogInformation("[{StepName}] Order {OrderId} validated successfully", Name, order.Id);

        await Task.CompletedTask;
    }
}
