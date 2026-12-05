using Microsoft.Extensions.DependencyInjection;

namespace Novolis.WorkflowEngine;

/// <summary>
/// Runs registered workflows with one scoped service graph per execution.
/// </summary>
public sealed class WorkflowEngine(
    WorkflowRegistry registry,
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider) : IWorkflowEngine
{
    /// <inheritdoc />
    public ValueTask<WorkflowExecutionResult> ExecuteAsync<TInput>(
        string workflowName,
        TInput input,
        CancellationToken cancellationToken = default)
        where TInput : class =>
        ExecuteAsync(workflowName, (object?)input, cancellationToken);

    /// <inheritdoc />
    public async ValueTask<WorkflowExecutionResult> ExecuteAsync(
        string workflowName,
        object? input,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workflowName);

        var definition = registry.GetDefinition(workflowName);
        var startedAt = timeProvider.GetUtcNow();
        var runId = WorkflowRunId.New();

        await using var scope = scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var context = new WorkflowContext(
            definition.Name,
            runId,
            startedAt);

        if (input is null || !definition.InputType.IsInstanceOfType(input))
        {
            throw new WorkflowContractException(
                definition.Name,
                definition.InputType,
                input);
        }

        var pipeline = WorkflowEnginePipelineBuilder.Build(definition, services);
        return await WorkflowEngineExecution.RunAsync(
            definition,
            runId,
            startedAt,
            input,
            context,
            pipeline,
            cancellationToken,
            timeProvider).ConfigureAwait(false);
    }
}
