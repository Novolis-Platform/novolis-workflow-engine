using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

internal static class LayeredGraphDestinationLayer
{
    public static void Apply(
        NodeId current,
        NodeId destination,
        Dictionary<NodeId, int> layers,
        Dictionary<NodeId, int> indegree,
        PriorityQueue<NodeId, NodeId> pending)
    {
        BumpLayer(current, destination, layers);
        TryEnqueueWhenReady(destination, indegree, pending);
    }

    static void BumpLayer(NodeId current, NodeId destination, Dictionary<NodeId, int> layers) =>
        layers[destination] = Math.Max(layers[destination], layers[current] + 1);

    static void TryEnqueueWhenReady(
        NodeId destination,
        Dictionary<NodeId, int> indegree,
        PriorityQueue<NodeId, NodeId> pending)
    {
        indegree[destination]--;
        if (indegree[destination] == 0)
            pending.Enqueue(destination, destination);
    }
}