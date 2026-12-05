using System.Collections.Immutable;
using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

internal static class LayeredGraphNodePlacement
{
    public static (
        Dictionary<NodeId, GraphRectangle> Positions,
        HashSet<NodeId> Pinned,
        ImmutableArray<GraphLayoutNode> Nodes) PlaceNodes<T>(
        Graph<T> graph,
        IReadOnlyDictionary<NodeId, int> layers,
        Func<GraphNode<T>, string>? labelSelector,
        GraphViewState viewState,
        GraphLayoutOptions options)
    {
        var positions = new Dictionary<NodeId, GraphRectangle>();
        var pinned = new HashSet<NodeId>();
        var nodesByLayer = graph.Nodes
            .GroupBy(node => layers[node.Id])
            .OrderBy(group => group.Key);

        foreach (var layer in nodesByLayer)
        {
            var index = 0;
            foreach (var node in layer.OrderBy(candidate => candidate.Id))
            {
                PlaceSingleNode(node, layer.Key, index, layers, viewState, options, positions, pinned);
                index++;
            }
        }

        var layoutNodes = graph.Nodes
            .OrderBy(node => node.Id)
            .Select(node => new GraphLayoutNode(
                node.Id.ToString(),
                labelSelector?.Invoke(node) ?? FormatLabel(node),
                positions[node.Id],
                layers[node.Id],
                pinned.Contains(node.Id)))
            .ToImmutableArray();

        return (positions, pinned, layoutNodes);
    }

    static void PlaceSingleNode<T>(
        GraphNode<T> node,
        int layerIndex,
        int index,
        IReadOnlyDictionary<NodeId, int> layers,
        GraphViewState viewState,
        GraphLayoutOptions options,
        Dictionary<NodeId, GraphRectangle> positions,
        HashSet<NodeId> pinned)
    {
        var key = node.Id.ToString();
        var pinnedPosition = default(GraphPoint);
        var isPinned = options.RespectPinnedPositions &&
            viewState.PinnedPositions.TryGetValue(key, out pinnedPosition);
        var point = isPinned
            ? pinnedPosition
            : new GraphPoint(
                options.CanvasPadding +
                layers[node.Id] * (options.NodeWidth + options.LayerSpacing),
                options.CanvasPadding +
                index * (options.NodeHeight + options.NodeSpacing));

        positions[node.Id] = new GraphRectangle(
            point.X,
            point.Y,
            options.NodeWidth,
            options.NodeHeight);
        if (isPinned)
            pinned.Add(node.Id);
    }

    static string FormatLabel<T>(GraphNode<T> node)
    {
        var value = node.Value?.ToString();
        return string.IsNullOrWhiteSpace(value)
            ? node.Id.ToString()
            : value;
    }
}