using System.Collections.Immutable;
using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

/// <summary>
/// Produces a stable left-to-right layered layout.
/// </summary>
public sealed class LayeredGraphLayout : IGraphLayoutEngine
{
    /// <inheritdoc />
    public GraphLayoutResult Layout<T>(
        Graph<T> graph,
        Func<GraphNode<T>, string>? labelSelector = null,
        GraphViewState? viewState = null,
        GraphLayoutOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        options ??= new GraphLayoutOptions();
        options.Validate();
        viewState ??= new GraphViewState();

        var layers = LayeredGraphLayerAssignment.Calculate(graph);
        var (positions, _, layoutNodes) = LayeredGraphNodePlacement.PlaceNodes(
            graph,
            layers,
            labelSelector,
            viewState,
            options);

        var layoutEdges = LayeredGraphEdgeLayout.Build(graph, positions, layers, options);

        return new GraphLayoutResult
        {
            Nodes = layoutNodes,
            Edges = layoutEdges,
            Bounds = CalculateBounds(layoutNodes),
        };
    }

    private static GraphRectangle CalculateBounds(
        IReadOnlyList<GraphLayoutNode> nodes)
    {
        if (nodes.Count == 0)
        {
            return new GraphRectangle(0d, 0d, 0d, 0d);
        }

        var minX = nodes.Min(node => node.Bounds.X);
        var minY = nodes.Min(node => node.Bounds.Y);
        var maxX = nodes.Max(node => node.Bounds.Right);
        var maxY = nodes.Max(node => node.Bounds.Bottom);
        return new GraphRectangle(
            minX,
            minY,
            maxX - minX,
            maxY - minY);
    }
}
