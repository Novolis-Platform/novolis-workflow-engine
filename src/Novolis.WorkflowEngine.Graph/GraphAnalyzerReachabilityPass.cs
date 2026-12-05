namespace Novolis.WorkflowEngine.Graph;

internal static class GraphAnalyzerReachabilityPass
{
    public static void AppendInaccessibleDiagnostics(
        GraphAnalysisOptions options,
        IReadOnlySet<NodeId> nodeSet,
        IReadOnlyList<NodeId> nodeIds,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        IEnumerable<GraphEdge> edges,
        List<GraphDiagnostic> diagnostics)
    {
        if (!options.RequireReachabilityFromRoots)
            return;

        var roots = options.Roots?.Where(nodeSet.Contains).ToArray()
            ?? nodeIds.Where(nodeId =>
                !edges.Any(edge => edge.To == nodeId && nodeSet.Contains(edge.From)))
                .ToArray();
        var reachable = Reachable(nodeSet, adjacency, roots);
        foreach (var inaccessible in nodeIds.Where(nodeId => !reachable.Contains(nodeId)))
        {
            diagnostics.Add(new GraphDiagnostic(
                GraphDiagnosticCode.InaccessibleNode,
                GraphDiagnosticSeverity.Error,
                $"Node '{inaccessible}' is not reachable from the configured roots.",
                NodeId: inaccessible));
        }
    }

    static IReadOnlySet<NodeId> Reachable(
        IReadOnlySet<NodeId> nodeSet,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        IEnumerable<NodeId> roots)
    {
        var reachable = new HashSet<NodeId>();
        var pending = new Queue<NodeId>();
        foreach (var root in roots.OrderBy(nodeId => nodeId))
        {
            if (nodeSet.Contains(root) && reachable.Add(root))
                pending.Enqueue(root);
        }

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            foreach (var next in adjacency[current])
            {
                if (reachable.Add(next))
                    pending.Enqueue(next);
            }
        }

        return reachable;
    }
}