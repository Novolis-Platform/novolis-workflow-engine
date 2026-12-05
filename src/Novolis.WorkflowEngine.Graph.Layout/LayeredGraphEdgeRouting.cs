using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

internal static class LayeredGraphEdgeRouting
{
    public static IReadOnlyList<GraphPoint> Route(
        GraphRectangle source,
        GraphRectangle target,
        int sourceLayer,
        int targetLayer,
        GraphLayoutOptions options)
    {
        var start = new GraphPoint(source.Right, source.CenterY);
        var end = new GraphPoint(target.X, target.CenterY);
        if (targetLayer > sourceLayer && target.X >= source.Right)
            return [start, end];

        var bendX = Math.Max(source.Right, target.Right) +
            options.LayerSpacing / 2d;
        return
        [
            start,
            new GraphPoint(bendX, start.Y),
            new GraphPoint(bendX, end.Y),
            end,
        ];
    }
}