// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class PropertyOrField : MemberAccess
{
    protected PropertyOrField(INode node, IGraph graph) : base(node, graph, Vocabulary.PropertyOrField) { }

    public static PropertyOrField Wrap(INode node, IGraph graph) => node switch
    {
        PropertyOrField { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
