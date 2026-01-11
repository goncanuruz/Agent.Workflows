using Agent.Workflows.Application.Agents;
using Agent.Workflows.Application.Workflows;

namespace Agent.Workflows.Application.Abstractions;

public interface IAgentInvoker
{
    Task InvokeAsync<TAgent>(WorkflowContext context, CancellationToken cancellationToken)
        where TAgent : IAgent;
}
