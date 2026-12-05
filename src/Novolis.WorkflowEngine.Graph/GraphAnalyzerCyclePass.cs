namespace Novolis.WorkflowEngine.Graph;

internal static class GraphAnalyzerCyclePass
{
    public static void AppendCycleDiagnostics(
        GraphAnalysisOptions options,
        IReadOnlyList<IReadOnlyList<NodeId>> components,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        List<GraphDiagnostic> diagnostics)
    {
        foreach (var component in SelectCyclicComponents(components, adjacency))
        {
            diagnostics.Add(new GraphDiagnostic(
                GraphDiagnosticCode.Cycle,
                options.RejectCycles
                    ? GraphDiagnosticSeverity.Error
                    : GraphDiagnosticSeverity.Warning,
                $"Graph contains a cycle involving {string.Join(", ", component)}.",
                NodeId: component[0]));
        }
    }

    static IEnumerable<IReadOnlyList<NodeId>> SelectCyclicComponents(
        IReadOnlyList<IReadOnlyList<NodeId>> components,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency) =>
        components.Where(component =>
            component.Count > 1 ||
            (component.Count == 1 && adjacency[component[0]].Contains(component[0])));
}