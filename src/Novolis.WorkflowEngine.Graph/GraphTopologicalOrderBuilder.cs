namespace Novolis.WorkflowEngine.Graph;

internal static class GraphTopologicalOrderBuilder
{
    public static IReadOnlyList<NodeId> Create(
        IReadOnlyList<NodeId> nodeIds,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency)
    {
        var incoming = CountIncoming(nodeIds, adjacency);
        var ready = new SortedSet<NodeId>(
            incoming.Where(pair => pair.Value == 0).Select(pair => pair.Key));
        return DrainReadyQueue(adjacency, incoming, ready, nodeIds.Count);
    }

    static Dictionary<NodeId, int> CountIncoming(
        IReadOnlyList<NodeId> nodeIds,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency)
    {
        var incoming = nodeIds.ToDictionary(nodeId => nodeId, _ => 0);
        foreach (var destinations in adjacency.Values)
        {
            foreach (var destination in destinations)
                incoming[destination]++;
        }

        return incoming;
    }

    static List<NodeId> DrainReadyQueue(
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        Dictionary<NodeId, int> incoming,
        SortedSet<NodeId> ready,
        int capacity)
    {
        var order = new List<NodeId>(capacity);
        while (ready.Count > 0)
        {
            var current = ready.Min;
            ready.Remove(current);
            order.Add(current);
            DecrementIncoming(adjacency[current], incoming, ready);
        }

        return order;
    }

    static void DecrementIncoming(
        SortedSet<NodeId> destinations,
        Dictionary<NodeId, int> incoming,
        SortedSet<NodeId> ready)
    {
        foreach (var next in destinations)
        {
            incoming[next]--;
            if (incoming[next] == 0)
                ready.Add(next);
        }
    }
}