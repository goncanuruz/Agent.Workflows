using Agent.Workflows.Application.Abstractions;
using Agent.Workflows.Application.Agents;
using Agent.Workflows.Application.Steps;
using Agent.Workflows.Application.Workflows;
using Agent.Workflows.Domain.Entities;
using Agent.Workflows.Domain.Enums;
using Agent.Workflows.Infrastructure.Agents;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IAgentInvoker, AgentInvoker>();

builder.Services.Scan(scan => scan
    .FromAssemblyOf<IAgent>()
    .AddClasses(classes => classes.AssignableTo<IAgent>())
    .AsSelf()
    .WithTransientLifetime());

builder.Services.Scan(scan => scan
    .FromAssemblyOf<IWorkflowStep>()
    .AddClasses(classes => classes.AssignableTo<IWorkflowStep>())
    .AsImplementedInterfaces()
    .WithTransientLifetime());

builder.Services.AddTransient<IWorkflow, OrderWorkflow>();

var app = builder.Build();

app.MapPost("/run-order-workflow", async (
    OrderRequest request,
    IWorkflow workflow,
    CancellationToken cancellationToken) =>
{
    var context = new WorkflowContext();

    var order = new Order
    {
        Id = request.OrderId ?? Guid.NewGuid(),
        CustomerId = request.CustomerId,
        TotalAmount = request.TotalAmount,
        Items = request.Items,
        Status = OrderStatus.Created,
        CreatedAt = DateTime.UtcNow
    };

    context.Set("Order", order);
    context.Set("OrderId", order.Id);

    var result = await workflow.ExecuteAsync(context, cancellationToken);

    var completedOrder = result.Get<Order>("Order");
    var workflowCompleted = result.Get<bool>("WorkflowCompleted");

    return Results.Ok(new
    {
        Success = workflowCompleted,
        Order = completedOrder,
        WorkflowCompletedAt = result.Get<DateTime>("WorkflowCompletedAt"),
        NotificationMessage = result.Get<string>("NotificationMessage")
    });
});

app.Run();

public record OrderRequest(
    Guid? OrderId,
    string CustomerId,
    decimal TotalAmount,
    List<string> Items
);
