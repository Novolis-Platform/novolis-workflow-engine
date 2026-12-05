namespace Novolis.WorkflowEngine.Graph;

internal static class GraphTopologicalOrder
{
    public static IReadOnlyList<NodeId> Create(
        IReadOnlyList<NodeId> nodeIds,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency) =>
        GraphTopologicalOrderBuilder.Create(nodeIds, adjacency);
}