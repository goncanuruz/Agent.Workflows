using Agent.Workflows.Application.Workflows;

namespace Agent.Workflows.Application.Steps;

public interface IWorkflowStep
{
    string Name { get; }
    int Order { get; }
    Task ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken);
}
