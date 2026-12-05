namespace Novolis.WorkflowEngine.Graph;

internal static class GraphStronglyConnectedComponents
{
    public static IReadOnlyList<IReadOnlyList<NodeId>> Find(
        IReadOnlyList<NodeId> nodeIds,
        IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency)
    {
        var state = new TarjanState(nodeIds, adjacency);
        foreach (var nodeId in nodeIds.OrderBy(candidate => candidate))
        {
            if (!state.Indices.ContainsKey(nodeId))
                state.Visit(nodeId);
        }

        state.Components.Sort((left, right) => left[0].CompareTo(right[0]));
        return state.Components;
    }

    sealed class TarjanState
    {
        readonly IReadOnlyDictionary<NodeId, SortedSet<NodeId>> _adjacency;
        int _index;
        internal readonly Dictionary<NodeId, int> Indices = new();
        internal readonly Dictionary<NodeId, int> LowLinks = new();
        readonly Stack<NodeId> _stack = new();
        readonly HashSet<NodeId> _onStack = new();
        internal readonly List<IReadOnlyList<NodeId>> Components = new();

        internal TarjanState(
            IReadOnlyList<NodeId> nodeIds,
            IReadOnlyDictionary<NodeId, SortedSet<NodeId>> adjacency)
        {
            _adjacency = adjacency;
            _ = nodeIds;
        }

        internal void Visit(NodeId nodeId)
        {
            Indices[nodeId] = _index;
            LowLinks[nodeId] = _index;
            _index++;
            _stack.Push(nodeId);
            _onStack.Add(nodeId);

            foreach (var next in _adjacency[nodeId])
            {
                if (!Indices.ContainsKey(next))
                {
                    Visit(next);
                    LowLinks[nodeId] = Math.Min(LowLinks[nodeId], LowLinks[next]);
                }
                else if (_onStack.Contains(next))
                {
                    LowLinks[nodeId] = Math.Min(LowLinks[nodeId], Indices[next]);
                }
            }

            if (LowLinks[nodeId] != Indices[nodeId])
                return;

            Components.Add(PopComponent(nodeId));
        }

        List<NodeId> PopComponent(NodeId nodeId)
        {
            var component = new List<NodeId>();
            NodeId member;
            do
            {
                member = _stack.Pop();
                _onStack.Remove(member);
                component.Add(member);
            }
            while (member != nodeId);

            component.Sort();
            return component;
        }
    }
}