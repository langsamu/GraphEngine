// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class IfThen : Condition
{
    protected IfThen(INode node, IGraph graph) : base(node, graph, Vocabulary.IfThen) { }

    public static new IfThen Wrap(INode node, IGraph graph) => node switch
    {
        IfThen { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
