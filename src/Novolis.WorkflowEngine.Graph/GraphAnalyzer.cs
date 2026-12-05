using System.Collections.Frozen;

namespace Novolis.WorkflowEngine.Graph;

/// <summary>
/// Performs deterministic structural graph analysis.
/// </summary>
public sealed class GraphAnalyzer : IGraphAnalyzer
{
    /// <summary>
    /// Shared stateless analyzer.
    /// </summary>
    public static GraphAnalyzer Default { get; } = new();

    /// <inheritdoc />
    public GraphAnalysis Analyze<T>(
        Graph<T> graph,
        GraphAnalysisOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        options ??= GraphAnalysisOptions.Default;

        var diagnostics = new List<GraphDiagnostic>();
        var nodeGroups = graph.Nodes
            .GroupBy(node => node.Id)
            .OrderBy(group => group.Key)
            .ToArray();
        var nodeIds = nodeGroups.Select(group => group.Key).ToArray();
        var nodeSet = nodeIds.ToFrozenSet();

        GraphAnalyzerNodePass.AppendDuplicateNodeDiagnostics(nodeGroups, diagnostics);
        var adjacency = GraphAnalyzerNodePass.CreateAdjacency(nodeIds);
        var endpointPairs = new HashSet<(NodeId From, NodeId To)>();
        GraphAnalyzerEdgePass.AppendDiagnostics(
            graph,
            options,
            nodeSet,
            adjacency,
            endpointPairs,
            diagnostics);

        var components = GraphStronglyConnectedComponents.Find(nodeIds, adjacency);
        GraphAnalyzerCyclePass.AppendCycleDiagnostics(options, components, adjacency, diagnostics);
        var cyclicComponents = components
            .Where(component =>
                component.Count > 1 ||
                (component.Count == 1 && adjacency[component[0]].Contains(component[0])))
            .ToArray();

        GraphAnalyzerReachabilityPass.AppendInaccessibleDiagnostics(
            options,
            nodeSet,
            nodeIds,
            adjacency,
            graph.Edges,
            diagnostics);

        return GraphAnalysisFinalize.Complete(
            diagnostics,
            components,
            nodeIds,
            adjacency,
            cyclicComponents);
    }

    /// <summary>
    /// Computes the changed nodes and every node reachable downstream from them.
    /// </summary>
    /// <typeparam name="T">The node value type.</typeparam>
    /// <param name="graph">The graph to traverse.</param>
    /// <param name="changedNodeIds">The changed node identities.</param>
    /// <returns>The affected node identities in stable order.</returns>
    public IReadOnlySet<NodeId> AffectedDownstream<T>(
        Graph<T> graph,
        IEnumerable<NodeId> changedNodeIds)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(changedNodeIds);

        var knownNodes = graph.Nodes.Select(node => node.Id).ToFrozenSet();
        var affected = new HashSet<NodeId>(
            changedNodeIds.Where(knownNodes.Contains));
        var pending = new Queue<NodeId>(affected.OrderBy(nodeId => nodeId));

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            foreach (var downstream in graph.Downstream(current))
            {
                if (affected.Add(downstream))
                {
                    pending.Enqueue(downstream);
                }
            }
        }

        return affected.ToFrozenSet();
    }

    /// <summary>
    /// Creates a deterministic topological order for an acyclic graph.
    /// </summary>
    /// <typeparam name="T">The node value type.</typeparam>
    /// <param name="graph">The graph to order.</param>
    /// <returns>The topological order.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the graph is invalid or cyclic.
    /// </exception>
    public IReadOnlyList<NodeId> TopologicalSort<T>(Graph<T> graph)
    {
        var analysis = Analyze(graph);
        if (!analysis.IsValid || !analysis.IsAcyclic)
        {
            throw new InvalidOperationException(
                "The graph cannot be topologically ordered under the default policy.");
        }

        return analysis.TopologicalOrder;
    }

}
