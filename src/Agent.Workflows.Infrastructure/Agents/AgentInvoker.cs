using Agent.Workflows.Application.Abstractions;
using Agent.Workflows.Application.Agents;
using Agent.Workflows.Application.Workflows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Agent.Workflows.Infrastructure.Agents;

public class AgentInvoker : IAgentInvoker
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AgentInvoker> _logger;

    public AgentInvoker(IServiceProvider serviceProvider, ILogger<AgentInvoker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task InvokeAsync<TAgent>(WorkflowContext context, CancellationToken cancellationToken)
        where TAgent : IAgent
    {
        var agent = _serviceProvider.GetRequiredService<TAgent>();

        _logger.LogInformation("[AgentInvoker] Invoking agent: {AgentName}", agent.Name);

        await agent.ExecuteAsync(context, cancellationToken);

        _logger.LogInformation("[AgentInvoker] Agent {AgentName} completed", agent.Name);
    }
}
