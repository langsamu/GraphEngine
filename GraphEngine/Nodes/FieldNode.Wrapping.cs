// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class FieldNode : MemberAccessNode
{
    protected FieldNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Field) { }

    public static FieldNode Wrap(INode node, IGraph graph) => node switch
    {
        FieldNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
