namespace Novolis.WorkflowEngine.Graph;

internal static class GraphAnalyzerNodePass
{
    public static void AppendDuplicateNodeDiagnostics<T>(
        IGrouping<NodeId, GraphNode<T>>[] nodeGroups,
        List<GraphDiagnostic> diagnostics)
    {
        foreach (var group in nodeGroups.Where(group => group.Count() > 1))
        {
            diagnostics.Add(new GraphDiagnostic(
                GraphDiagnosticCode.DuplicateNodeId,
                GraphDiagnosticSeverity.Error,
                $"Node identity '{group.Key}' occurs {group.Count()} times.",
                NodeId: group.Key));
        }
    }

    public static Dictionary<NodeId, SortedSet<NodeId>> CreateAdjacency(
        IReadOnlyList<NodeId> nodeIds) =>
        nodeIds.ToDictionary(
            nodeId => nodeId,
            _ => new SortedSet<NodeId>());
}