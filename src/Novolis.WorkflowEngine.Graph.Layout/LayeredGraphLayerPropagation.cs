using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

internal static class LayeredGraphLayerPropagation
{
    public static HashSet<NodeId> Propagate<T>(
        GraphNode<T>[] nodes,
        Dictionary<NodeId, int> layers,
        LayeredGraphIndegreeMaps maps)
    {
        var pending = new PriorityQueue<NodeId, NodeId>();
        foreach (var node in nodes.Where(node => maps.Indegree[node.Id] == 0))
            pending.Enqueue(node.Id, node.Id);

        var visited = new HashSet<NodeId>();
        while (pending.TryDequeue(out var current, out _))
        {
            visited.Add(current);
            foreach (var destination in maps.Outgoing[current])
            {
                LayeredGraphDestinationLayer.Apply(
                    current,
                    destination,
                    layers,
                    maps.Indegree,
                    pending);
            }
        }

        return visited;
    }

    public static void AssignFallbackLayers<T>(
        GraphNode<T>[] nodes,
        Dictionary<NodeId, int> layers,
        HashSet<NodeId> visited)
    {
        var nextLayer = layers.Values.DefaultIfEmpty(0).Max() + 1;
        foreach (var node in nodes.Where(node => !visited.Contains(node.Id)))
            layers[node.Id] = nextLayer++;
    }
}