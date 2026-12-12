// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class PropertyOrFieldNode : MemberAccessNode
{
    protected PropertyOrFieldNode(INode node, IGraph graph) : base(node, graph, Vocabulary.PropertyOrField) { }

    public static PropertyOrFieldNode Wrap(INode node, IGraph graph) => node switch
    {
        PropertyOrFieldNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
