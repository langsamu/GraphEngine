// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class EmptyNode : ExpressionNode
{
    protected EmptyNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Empty) { }

    public static EmptyNode Wrap(INode node, IGraph graph) => node switch
    {
        EmptyNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
