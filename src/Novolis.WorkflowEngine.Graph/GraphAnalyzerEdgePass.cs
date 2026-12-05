namespace Novolis.WorkflowEngine.Graph;

internal static class GraphAnalyzerEdgePass
{
    public static void AppendDiagnostics<T>(
        Graph<T> graph,
        GraphAnalysisOptions options,
        IReadOnlySet<NodeId> nodeSet,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        HashSet<(NodeId From, NodeId To)> endpointPairs,
        List<GraphDiagnostic> diagnostics)
    {
        var edgeIdGroups = graph.Edges
            .GroupBy(edge => edge.Id)
            .OrderBy(group => group.Key)
            .ToArray();

        foreach (var group in edgeIdGroups.Where(group => group.Count() > 1))
        {
            diagnostics.Add(new GraphDiagnostic(
                GraphDiagnosticCode.DuplicateEdgeId,
                GraphDiagnosticSeverity.Error,
                $"Edge identity '{group.Key}' occurs {group.Count()} times.",
                EdgeId: group.Key));
        }

        foreach (var edge in graph.Edges.OrderBy(candidate => candidate.Id))
            AppendEdgeDiagnostics(edge, options, nodeSet, adjacency, endpointPairs, diagnostics);
    }

    static void AppendEdgeDiagnostics(
        GraphEdge edge,
        GraphAnalysisOptions options,
        IReadOnlySet<NodeId> nodeSet,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        HashSet<(NodeId From, NodeId To)> endpointPairs,
        List<GraphDiagnostic> diagnostics)
    {
        var hasSource = nodeSet.Contains(edge.From);
        var hasDestination = nodeSet.Contains(edge.To);

        if (!hasSource)
        {
            diagnostics.Add(new GraphDiagnostic(
                GraphDiagnosticCode.MissingSourceNode,
                GraphDiagnosticSeverity.Error,
                $"Edge '{edge.Id}' refers to missing source node '{edge.From}'.",
                NodeId: edge.From,
                EdgeId: edge.Id));
        }

        if (!hasDestination)
        {
            diagnostics.Add(new GraphDiagnostic(
                GraphDiagnosticCode.MissingDestinationNode,
                GraphDiagnosticSeverity.Error,
                $"Edge '{edge.Id}' refers to missing destination node '{edge.To}'.",
                NodeId: edge.To,
                EdgeId: edge.Id));
        }

        if (hasSource && hasDestination)
        {
            if (!endpointPairs.Add((edge.From, edge.To)))
            {
                diagnostics.Add(new GraphDiagnostic(
                    GraphDiagnosticCode.DuplicateEdgeEndpoints,
                    options.RejectDuplicateEdgeEndpoints
                        ? GraphDiagnosticSeverity.Error
                        : GraphDiagnosticSeverity.Warning,
                    $"Multiple edges connect '{edge.From}' to '{edge.To}'.",
                    EdgeId: edge.Id));
            }

            adjacency[edge.From].Add(edge.To);
        }

        if (edge.From == edge.To)
        {
            diagnostics.Add(new GraphDiagnostic(
                GraphDiagnosticCode.SelfLoop,
                options.RejectSelfLoops
                    ? GraphDiagnosticSeverity.Error
                    : GraphDiagnosticSeverity.Warning,
                $"Edge '{edge.Id}' is a self-loop on node '{edge.From}'.",
                NodeId: edge.From,
                EdgeId: edge.Id));
        }
    }
}