// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ExpressionTypeNode : GraphWrapperNode
{
    protected ExpressionTypeNode(INode node, IGraph graph) : base(node, graph) { }

    internal static ExpressionTypeNode Wrap(INode node, IGraph graph) => node switch
    {
        ExpressionTypeNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ExpressionTypeNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
