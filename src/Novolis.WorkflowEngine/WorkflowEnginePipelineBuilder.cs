using Microsoft.Extensions.DependencyInjection;

namespace Novolis.WorkflowEngine;

internal static class WorkflowEnginePipelineBuilder
{
    public static WorkflowDelegate Build(
        WorkflowDefinition definition,
        IServiceProvider services)
    {
        WorkflowDelegate pipeline = (value, currentContext, token) =>
            definition.ExecuteAsync(services, value, currentContext, token);
        for (var index = definition.MiddlewareTypes.Count - 1; index >= 0; index--)
        {
            var next = pipeline;
            var middlewareType = definition.MiddlewareTypes[index];
            var middleware = (IWorkflowMiddleware)services.GetRequiredService(middlewareType);
            pipeline = (value, currentContext, token) =>
                middleware.InvokeAsync(value, currentContext, next, token);
        }

        return pipeline;
    }
}