// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ArgumentInfo : GraphWrapperNode
{
    protected ArgumentInfo(INode node, IGraph graph) : base(node, graph) { }

    internal static ArgumentInfo Wrap(INode node, IGraph graph) => node switch
    {
        ArgumentInfo { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ArgumentInfo? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
