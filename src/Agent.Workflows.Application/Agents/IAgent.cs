using Agent.Workflows.Application.Workflows;

namespace Agent.Workflows.Application.Agents;

public interface IAgent
{
    string Name { get; }
    Task ExecuteAsync(WorkflowContext context, CancellationToken cancellationToken);
}
