using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

internal static class LayeredGraphLayerAssignment
{
    public static Dictionary<NodeId, int> Calculate<T>(Graph<T> graph)
    {
        var nodes = graph.Nodes.OrderBy(node => node.Id).ToArray();
        var layers = nodes.ToDictionary(node => node.Id, _ => 0);
        var maps = LayeredGraphIndegreeMaps.Create(nodes, graph);
        var visited = LayeredGraphLayerPropagation.Propagate(nodes, layers, maps);
        LayeredGraphLayerPropagation.AssignFallbackLayers(nodes, layers, visited);
        return layers;
    }
}