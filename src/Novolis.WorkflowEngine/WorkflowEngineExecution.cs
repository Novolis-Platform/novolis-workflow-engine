namespace Novolis.WorkflowEngine;

internal static class WorkflowEngineExecution
{
    public static async ValueTask<WorkflowExecutionResult> RunAsync(
        WorkflowDefinition definition,
        WorkflowRunId runId,
        DateTimeOffset startedAt,
        object input,
        WorkflowContext context,
        WorkflowDelegate pipeline,
        CancellationToken cancellationToken,
        TimeProvider timeProvider)
    {
        try
        {
            await pipeline(input, context, cancellationToken).ConfigureAwait(false);
            return Success(definition.Name, runId, startedAt, timeProvider.GetUtcNow());
        }
        catch (OperationCanceledException exception) when (cancellationToken.IsCancellationRequested)
        {
            return Canceled(definition.Name, runId, startedAt, timeProvider.GetUtcNow(), exception);
        }
        catch (Exception exception)
        {
            return Failed(definition.Name, runId, startedAt, timeProvider.GetUtcNow(), exception);
        }
    }

    static WorkflowExecutionResult Success(
        string name,
        WorkflowRunId runId,
        DateTimeOffset startedAt,
        DateTimeOffset completedAt) =>
        new(name, runId, WorkflowStatus.Succeeded, startedAt, completedAt, null);

    static WorkflowExecutionResult Canceled(
        string name,
        WorkflowRunId runId,
        DateTimeOffset startedAt,
        DateTimeOffset completedAt,
        Exception exception) =>
        new(name, runId, WorkflowStatus.Canceled, startedAt, completedAt, exception);

    static WorkflowExecutionResult Failed(
        string name,
        WorkflowRunId runId,
        DateTimeOffset startedAt,
        DateTimeOffset completedAt,
        Exception exception) =>
        new(name, runId, WorkflowStatus.Failed, startedAt, completedAt, exception);
}