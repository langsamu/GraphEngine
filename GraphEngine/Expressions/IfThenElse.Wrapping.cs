// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class IfThenElse : Condition
{
    protected IfThenElse(INode node, IGraph graph) : base(node, graph, Vocabulary.IfThenElse) { }

    public static new IfThenElse Wrap(INode node, IGraph graph) => node switch
    {
        IfThenElse { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
