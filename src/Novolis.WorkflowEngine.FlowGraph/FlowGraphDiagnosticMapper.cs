using Novolis.WorkflowEngine.Flow;
using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.FlowGraph;

internal static class FlowGraphDiagnosticMapper
{
    public static FlowGraphDiagnostic ToGraphDiagnostic(
        FlowDiagnostic diagnostic,
        EdgeId edgeId,
        NodeId nodeId) =>
        new(
            diagnostic.Code switch
            {
                FlowDiagnosticCode.SourceIsNotOutput =>
                    FlowGraphDiagnosticCode.SourceIsNotOutput,
                FlowDiagnosticCode.DestinationIsNotInput =>
                    FlowGraphDiagnosticCode.DestinationIsNotInput,
                FlowDiagnosticCode.TypeMismatch => FlowGraphDiagnosticCode.TypeMismatch,
                FlowDiagnosticCode.CardinalityExceeded =>
                    FlowGraphDiagnosticCode.CardinalityExceeded,
                FlowDiagnosticCode.InvalidPort => FlowGraphDiagnosticCode.MissingSourcePort,
                _ => throw new ArgumentOutOfRangeException(),
            },
            (FlowGraphDiagnosticSeverity)diagnostic.Severity,
            diagnostic.Message,
            nodeId,
            edgeId,
            diagnostic.SourcePort,
            diagnostic.DestinationPort);

    public static IReadOnlyList<FlowGraphDiagnostic> SortDiagnostics(
        IEnumerable<FlowGraphDiagnostic> diagnostics) =>
        diagnostics
            .OrderBy(diagnostic => diagnostic.Code)
            .ThenBy(diagnostic => diagnostic.NodeId)
            .ThenBy(diagnostic => diagnostic.EdgeId)
            .ThenBy(diagnostic => diagnostic.Message, StringComparer.Ordinal)
            .ToArray();
}