// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ReferenceNotEqualNode : BinaryNode
{
    protected ReferenceNotEqualNode(INode node, IGraph graph) : base(node, graph, Vocabulary.ReferenceNotEqual) { }

    public static new ReferenceNotEqualNode Wrap(INode node, IGraph graph) => node switch
    {
        ReferenceNotEqualNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
