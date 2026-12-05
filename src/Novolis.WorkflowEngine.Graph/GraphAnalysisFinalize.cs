namespace Novolis.WorkflowEngine.Graph;

internal static class GraphAnalysisFinalize
{
    public static GraphAnalysis Complete(
        List<GraphDiagnostic> diagnostics,
        IReadOnlyList<IReadOnlyList<NodeId>> components,
        IReadOnlyList<NodeId> nodeIds,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        IReadOnlyList<IReadOnlyList<NodeId>> cyclicComponents)
    {
        var isAcyclic = cyclicComponents.Count == 0;
        var hasIdentityOrEndpointErrors = diagnostics.Any(diagnostic =>
            diagnostic.Severity == GraphDiagnosticSeverity.Error &&
            diagnostic.Code is
                GraphDiagnosticCode.DuplicateNodeId or
                GraphDiagnosticCode.DuplicateEdgeId or
                GraphDiagnosticCode.MissingSourceNode or
                GraphDiagnosticCode.MissingDestinationNode);
        var topologicalOrder = isAcyclic && !hasIdentityOrEndpointErrors
            ? GraphTopologicalOrder.Create(nodeIds, adjacency)
            : [];

        diagnostics.Sort(CompareDiagnostics);
        return new GraphAnalysis(
            diagnostics,
            components,
            topologicalOrder,
            isAcyclic);
    }

    static int CompareDiagnostics(GraphDiagnostic left, GraphDiagnostic right)
    {
        var codeComparison = left.Code.CompareTo(right.Code);
        if (codeComparison != 0)
            return codeComparison;

        var nodeComparison = Nullable.Compare(left.NodeId, right.NodeId);
        if (nodeComparison != 0)
            return nodeComparison;

        return Nullable.Compare(left.EdgeId, right.EdgeId);
    }
}