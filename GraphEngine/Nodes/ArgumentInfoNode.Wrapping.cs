// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArgumentInfoNode : GraphWrapperNode
{
    protected ArgumentInfoNode(INode node, IGraph graph) : base(node, graph) { }

    internal static ArgumentInfoNode Wrap(INode node, IGraph graph) => node switch
    {
        ArgumentInfoNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ArgumentInfoNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
