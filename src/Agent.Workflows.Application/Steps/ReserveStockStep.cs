using Agent.Workflows.Application.Workflows;
using Agent.Workflows.Domain.Entities;
using Agent.Workflows.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Agent.Workflows.Application.Steps;

public class ReserveStockStep : IWorkflowStep
{
    private readonly ILogger<ReserveStockStep> _logger;

    public string Name => "ReserveStock";
    public int Order => 2;

    public ReserveStockStep(ILogger<ReserveStockStep> logger)
    {
        _logger = logger;
    }

    public async Task ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken)
    {
        _logger.LogInformation("[{StepName}] Reserving stock", Name);

        var order = context.Get<Order>("Order");
        if (order is null)
        {
            throw new InvalidOperationException("Order not found in context");
        }

        var reservationId = Guid.NewGuid();

        context.Set("StockReservationId", reservationId);

        _logger.LogInformation("[{StepName}] Stock reserved for order {OrderId} with reservation {ReservationId}",
            Name, order.Id, reservationId);

        await Task.CompletedTask;
    }
}
