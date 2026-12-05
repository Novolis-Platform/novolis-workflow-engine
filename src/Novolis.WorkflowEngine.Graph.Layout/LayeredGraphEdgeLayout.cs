using System.Collections.Immutable;
using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

internal static class LayeredGraphEdgeLayout
{
    public static ImmutableArray<GraphLayoutEdge> Build<T>(
        Graph<T> graph,
        IReadOnlyDictionary<NodeId, GraphRectangle> positions,
        IReadOnlyDictionary<NodeId, int> layers,
        GraphLayoutOptions options) =>
        graph.Edges
            .OrderBy(edge => edge.Id)
            .Where(edge => positions.ContainsKey(edge.From) &&
                           positions.ContainsKey(edge.To))
            .Select(edge => new GraphLayoutEdge(
                edge.From.ToString(),
                edge.To.ToString(),
                LayeredGraphEdgeRouting.Route(
                    positions[edge.From],
                    positions[edge.To],
                    layers[edge.From],
                    layers[edge.To],
                    options)))
            .ToImmutableArray();
}