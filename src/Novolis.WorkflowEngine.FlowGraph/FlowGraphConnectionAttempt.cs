using Novolis.WorkflowEngine.Flow;
using Novolis.WorkflowEngine.Graph;

namespace Novolis.WorkflowEngine.FlowGraph;

internal static class FlowGraphConnectionAttempt
{
    public static FlowGraphConnectionResult TryConnect(
        EdgeId edgeId,
        FlowPortReference source,
        FlowPortReference destination,
        IReadOnlyList<FlowNode> nodes,
        IReadOnlyList<FlowConnection> connections,
        IReadOnlyList<FlowSubgraphReference> subgraphs)
    {
        var diagnostics = new List<FlowGraphDiagnostic>();
        if (connections.Any(connection => connection.Id == edgeId))
        {
            diagnostics.Add(new FlowGraphDiagnostic(
                FlowGraphDiagnosticCode.DuplicateConnectionId,
                FlowGraphDiagnosticSeverity.Error,
                $"A connection with identity '{edgeId}' already exists.",
                EdgeId: edgeId));
        }

        var sourceNode = nodes.FirstOrDefault(node => node.Id == source.NodeId);
        var destinationNode = nodes.FirstOrDefault(node => node.Id == destination.NodeId);
        PortDescriptor? sourcePort = null;
        PortDescriptor? destinationPort = null;

        AppendSourceDiagnostics(edgeId, source, destination, sourceNode, ref sourcePort, diagnostics);
        AppendDestinationDiagnostics(edgeId, source, destination, destinationNode, ref destinationPort, diagnostics);

        if (sourcePort is not null && destinationPort is not null)
        {
            AppendContractDiagnostics(
                edgeId,
                source,
                destination,
                connections,
                sourcePort,
                destinationPort,
                diagnostics);
        }

        var unchanged = new FlowGraph(nodes, connections, subgraphs);
        if (diagnostics.Count > 0)
        {
            return new FlowGraphConnectionResult(
                false,
                unchanged,
                FlowGraphDiagnosticMapper.SortDiagnostics(diagnostics));
        }

        return new FlowGraphConnectionResult(
            true,
            new FlowGraph(
                nodes,
                connections.Append(new FlowConnection(edgeId, source, destination)),
                subgraphs),
            []);
    }

    static void AppendSourceDiagnostics(
        EdgeId edgeId,
        FlowPortReference source,
        FlowPortReference destination,
        FlowNode? sourceNode,
        ref PortDescriptor? sourcePort,
        List<FlowGraphDiagnostic> diagnostics)
    {
        if (sourceNode is null)
        {
            diagnostics.Add(new FlowGraphDiagnostic(
                FlowGraphDiagnosticCode.MissingSourceNode,
                FlowGraphDiagnosticSeverity.Error,
                $"Connection '{edgeId}' refers to missing source node '{source.NodeId}'.",
                NodeId: source.NodeId,
                EdgeId: edgeId,
                SourcePort: source.PortId,
                DestinationPort: destination.PortId));
            return;
        }

        if (!sourceNode.Descriptor.TryGetPort(source.PortId, out sourcePort))
        {
            diagnostics.Add(new FlowGraphDiagnostic(
                FlowGraphDiagnosticCode.MissingSourcePort,
                FlowGraphDiagnosticSeverity.Error,
                $"Node '{source.NodeId}' has no source port '{source.PortId}'.",
                NodeId: source.NodeId,
                EdgeId: edgeId,
                SourcePort: source.PortId,
                DestinationPort: destination.PortId));
        }
    }

    static void AppendDestinationDiagnostics(
        EdgeId edgeId,
        FlowPortReference source,
        FlowPortReference destination,
        FlowNode? destinationNode,
        ref PortDescriptor? destinationPort,
        List<FlowGraphDiagnostic> diagnostics)
    {
        if (destinationNode is null)
        {
            diagnostics.Add(new FlowGraphDiagnostic(
                FlowGraphDiagnosticCode.MissingDestinationNode,
                FlowGraphDiagnosticSeverity.Error,
                $"Connection '{edgeId}' refers to missing destination node '{destination.NodeId}'.",
                NodeId: destination.NodeId,
                EdgeId: edgeId,
                SourcePort: source.PortId,
                DestinationPort: destination.PortId));
            return;
        }

        if (!destinationNode.Descriptor.TryGetPort(destination.PortId, out destinationPort))
        {
            diagnostics.Add(new FlowGraphDiagnostic(
                FlowGraphDiagnosticCode.MissingDestinationPort,
                FlowGraphDiagnosticSeverity.Error,
                $"Node '{destination.NodeId}' has no destination port '{destination.PortId}'.",
                NodeId: destination.NodeId,
                EdgeId: edgeId,
                SourcePort: source.PortId,
                DestinationPort: destination.PortId));
        }
    }

    static void AppendContractDiagnostics(
        EdgeId edgeId,
        FlowPortReference source,
        FlowPortReference destination,
        IReadOnlyList<FlowConnection> connections,
        PortDescriptor sourcePort,
        PortDescriptor destinationPort,
        List<FlowGraphDiagnostic> diagnostics)
    {
        var existingSourceConnections = connections.Count(connection => connection.Source == source);
        var existingDestinationConnections = connections.Count(connection =>
            connection.Destination == destination);
        var contract = FlowConnectionValidator.Default.Validate(
            sourcePort,
            destinationPort,
            existingDestinationConnections,
            existingSourceConnections);
        diagnostics.AddRange(contract.Diagnostics.Select(diagnostic =>
            FlowGraphDiagnosticMapper.ToGraphDiagnostic(diagnostic, edgeId, source.NodeId)));
    }
}