using System.Collections.Frozen;
using Novolis.WorkflowEngine.Flow;
using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.FlowGraph;

internal static class FlowGraphReachability
{
    public static IReadOnlySet<NodeId> ReachableFrom(
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        FrozenSet<NodeId> known,
        IEnumerable<NodeId> roots)
    {
        var result = new HashSet<NodeId>();
        var pending = new Queue<NodeId>();
        EnqueueKnownRoots(roots, known, result, pending);
        FloodFill(adjacency, result, pending);
        return result.ToFrozenSet();
    }

    private static void EnqueueKnownRoots(
        IEnumerable<NodeId> roots,
        FrozenSet<NodeId> known,
        HashSet<NodeId> result,
        Queue<NodeId> pending)
    {
        foreach (var root in roots.Where(known.Contains).OrderBy(nodeId => nodeId))
        {
            if (result.Add(root))
                pending.Enqueue(root);
        }
    }

    private static void FloodFill(
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency,
        HashSet<NodeId> result,
        Queue<NodeId> pending)
    {
        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            foreach (var next in adjacency[current])
            {
                if (result.Add(next))
                    pending.Enqueue(next);
            }
        }
    }
}