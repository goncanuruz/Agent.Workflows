using Agent.Workflows.Application.Abstractions;
using Agent.Workflows.Application.Agents;
using Agent.Workflows.Application.Steps;
using Agent.Workflows.Application.Workflows;
using Agent.Workflows.Domain.Entities;
using Agent.Workflows.Domain.Enums;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Agent.Workflows.Tests;

public class OrderWorkflowTests
{
    private readonly ILogger<OrderWorkflow> _workflowLogger;
    private readonly ILogger<ValidateOrderStep> _validateLogger;
    private readonly ILogger<ReserveStockStep> _reserveLogger;
    private readonly ILogger<SendNotificationStep> _notificationLogger;
    private readonly IAgentInvoker _agentInvoker;

    public OrderWorkflowTests()
    {
        _workflowLogger = Substitute.For<ILogger<OrderWorkflow>>();
        _validateLogger = Substitute.For<ILogger<ValidateOrderStep>>();
        _reserveLogger = Substitute.For<ILogger<ReserveStockStep>>();
        _notificationLogger = Substitute.For<ILogger<SendNotificationStep>>();
        _agentInvoker = Substitute.For<IAgentInvoker>();
    }

    [Fact]
    public async Task ExecuteAsync_ShouldExecuteAllStepsInOrder_AndReturnCompletedContext()
    {
        var orderLogger = Substitute.For<ILogger<OrderAgent>>();
        var notificationAgentLogger = Substitute.For<ILogger<NotificationAgent>>();

        _agentInvoker.InvokeAsync<NotificationAgent>(Arg.Any<WorkflowContext>(), Arg.Any<CancellationToken>())
            .Returns(async callInfo =>
            {
                var agent = new NotificationAgent(notificationAgentLogger);
                await agent.ExecuteAsync(callInfo.Arg<WorkflowContext>(), callInfo.Arg<CancellationToken>());
            });

        _agentInvoker.InvokeAsync<OrderAgent>(Arg.Any<WorkflowContext>(), Arg.Any<CancellationToken>())
            .Returns(async callInfo =>
            {
                var agent = new OrderAgent(orderLogger);
                await agent.ExecuteAsync(callInfo.Arg<WorkflowContext>(), callInfo.Arg<CancellationToken>());
            });

        var steps = new List<IWorkflowStep>
        {
            new ValidateOrderStep(_validateLogger),
            new ReserveStockStep(_reserveLogger),
            new SendNotificationStep(_notificationLogger, _agentInvoker)
        };

        var workflow = new OrderWorkflow(_workflowLogger, steps, _agentInvoker);

        var context = new WorkflowContext();
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = "CUST-001",
            TotalAmount = 100.00m,
            Items = new List<string> { "Item1", "Item2" },
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        context.Set("Order", order);

        var result = await workflow.ExecuteAsync(context, CancellationToken.None);

        var resultOrder = result.Get<Order>("Order");
        Assert.NotNull(resultOrder);
        Assert.Equal(OrderStatus.Completed, resultOrder.Status);

        var validationResult = result.Get<string>("ValidationResult");
        Assert.Equal("Success", validationResult);

        var reservationId = result.Get<Guid>("StockReservationId");
        Assert.NotEqual(Guid.Empty, reservationId);

        var workflowCompleted = result.Get<bool>("WorkflowCompleted");
        Assert.True(workflowCompleted);

        await _agentInvoker.Received(1).InvokeAsync<NotificationAgent>(
            Arg.Any<WorkflowContext>(),
            Arg.Any<CancellationToken>());

        await _agentInvoker.Received(1).InvokeAsync<OrderAgent>(
            Arg.Any<WorkflowContext>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_ShouldThrowException_WhenOrderIsInvalid()
    {
        var steps = new List<IWorkflowStep>
        {
            new ValidateOrderStep(_validateLogger)
        };

        var workflow = new OrderWorkflow(_workflowLogger, steps, _agentInvoker);

        var context = new WorkflowContext();
        var invalidOrder = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = "CUST-001",
            TotalAmount = 0m,
            Items = new List<string>(),
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        context.Set("Order", invalidOrder);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            workflow.ExecuteAsync(context, CancellationToken.None));
    }

    [Fact]
    public async Task ValidateOrderStep_ShouldSetValidationResult_InContext()
    {
        var step = new ValidateOrderStep(_validateLogger);
        var context = new WorkflowContext();

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = "CUST-001",
            TotalAmount = 50.00m,
            Items = new List<string> { "Item1" },
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        context.Set("Order", order);

        await step.ExecuteAsync(context, CancellationToken.None);

        var validationResult = context.Get<string>("ValidationResult");
        Assert.Equal("Success", validationResult);
    }

    [Fact]
    public async Task ReserveStockStep_ShouldSetReservationId_InContext()
    {
        var step = new ReserveStockStep(_reserveLogger);
        var context = new WorkflowContext();

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = "CUST-001",
            TotalAmount = 50.00m,
            Items = new List<string> { "Item1" },
            Status = OrderStatus.Validated,
            CreatedAt = DateTime.UtcNow
        };

        context.Set("Order", order);

        await step.ExecuteAsync(context, CancellationToken.None);

        var reservationId = context.Get<Guid>("StockReservationId");
        Assert.NotEqual(Guid.Empty, reservationId);
    }

    [Fact]
    public void WorkflowContext_ShouldStoreAndRetrieveValues_TypeSafely()
    {
        var context = new WorkflowContext();

        context.Set("StringKey", "TestValue");
        context.Set("IntKey", 42);
        context.Set("GuidKey", Guid.NewGuid());

        var stringValue = context.Get<string>("StringKey");
        var intValue = context.Get<int>("IntKey");
        var guidValue = context.Get<Guid>("GuidKey");

        Assert.Equal("TestValue", stringValue);
        Assert.Equal(42, intValue);
        Assert.NotEqual(Guid.Empty, guidValue);
    }

    [Fact]
    public void WorkflowContext_TryGet_ShouldReturnFalse_WhenKeyDoesNotExist()
    {
        var context = new WorkflowContext();

        var result = context.TryGet<string>("NonExistentKey", out var value);

        Assert.False(result);
        Assert.Null(value);
    }
}
