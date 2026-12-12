// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BinaryOperationNode : BinderNode
{
    protected BinaryOperationNode(INode node, IGraph graph) : base(node, graph, Vocabulary.BinaryOperation) { }

    public static BinaryOperationNode Wrap(INode node, IGraph graph) => node switch
    {
        BinaryOperationNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
