using Agent.Workflows.Application.Abstractions;
using Agent.Workflows.Application.Agents;
using Agent.Workflows.Application.Steps;
using Microsoft.Extensions.Logging;

namespace Agent.Workflows.Application.Workflows;

public class OrderWorkflow : IWorkflow
{
    private readonly ILogger<OrderWorkflow> _logger;
    private readonly IEnumerable<IWorkflowStep> _steps;
    private readonly IAgentInvoker _agentInvoker;

    public string Name => "OrderWorkflow";

    public OrderWorkflow(
        ILogger<OrderWorkflow> logger,
        IEnumerable<IWorkflowStep> steps,
        IAgentInvoker agentInvoker)
    {
        _logger = logger;
        _steps = steps.OrderBy(s => s.Order).ToList();
        _agentInvoker = agentInvoker;
    }

    public async Task<WorkflowContext> ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken)
    {
        _logger.LogInformation("[{WorkflowName}] Starting workflow execution", Name);

        try
        {
            foreach (var step in _steps)
            {
                _logger.LogInformation("[{WorkflowName}] Executing step: {StepName}", Name, step.Name);

                await step.ExecuteAsync(context, cancellationToken);

                _logger.LogInformation("[{WorkflowName}] Step {StepName} completed", Name, step.Name);
            }

            await _agentInvoker.InvokeAsync<OrderAgent>(context, cancellationToken);

            context.Set("WorkflowCompleted", true);
            context.Set("WorkflowCompletedAt", DateTime.UtcNow);

            _logger.LogInformation("[{WorkflowName}] Workflow execution completed successfully", Name);

            return context;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[{WorkflowName}] Workflow execution failed", Name);
            context.Set("WorkflowCompleted", false);
            context.Set("WorkflowError", ex.Message);
            throw;
        }
    }
}
