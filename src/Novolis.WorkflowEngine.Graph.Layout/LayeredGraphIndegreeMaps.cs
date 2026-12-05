using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.Graph.Layout;

internal readonly struct LayeredGraphIndegreeMaps
{
    public Dictionary<NodeId, int> Indegree { get; }
    public Dictionary<NodeId, SortedSet<NodeId>> Outgoing { get; }

    public LayeredGraphIndegreeMaps(
        Dictionary<NodeId, int> indegree,
        Dictionary<NodeId, SortedSet<NodeId>> outgoing)
    {
        Indegree = indegree;
        Outgoing = outgoing;
    }

    public static LayeredGraphIndegreeMaps Create<T>(GraphNode<T>[] nodes, Graph<T> graph)
    {
        var indegree = nodes.ToDictionary(node => node.Id, _ => 0);
        var outgoing = nodes.ToDictionary(
            node => node.Id,
            _ => new SortedSet<NodeId>());

        foreach (var edge in graph.Edges.OrderBy(edge => edge.Id))
        {
            if (!outgoing.TryGetValue(edge.From, out var destinations) ||
                !indegree.ContainsKey(edge.To) ||
                !destinations.Add(edge.To))
            {
                continue;
            }

            indegree[edge.To]++;
        }

        return new LayeredGraphIndegreeMaps(indegree, outgoing);
    }
}