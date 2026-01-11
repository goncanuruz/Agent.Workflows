using Agent.Workflows.Application.Workflows;

namespace Agent.Workflows.Application.Workflows;

public interface IWorkflow
{
    string Name { get; }
    Task<WorkflowContext> ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken);
}
