// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Field : MemberAccess
{
    protected Field(INode node, IGraph graph) : base(node, graph, Vocabulary.Field) { }

    public static Field Wrap(INode node, IGraph graph) => node switch
    {
        Field { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
