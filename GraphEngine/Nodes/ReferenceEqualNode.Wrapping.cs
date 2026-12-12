// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ReferenceEqualNode : BinaryNode
{
    protected ReferenceEqualNode(INode node, IGraph graph) : base(node, graph, Vocabulary.ReferenceEqual) { }

    public static new ReferenceEqualNode Wrap(INode node, IGraph graph) => node switch
    {
        ReferenceEqualNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
