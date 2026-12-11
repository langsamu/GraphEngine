// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ExpressionType : GraphWrapperNode
{
    protected ExpressionType(INode node, IGraph graph) : base(node, graph) { }

    internal static ExpressionType Wrap(INode node, IGraph graph) => node switch
    {
        ExpressionType { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ExpressionType? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
