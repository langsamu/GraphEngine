// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Variable : Parameter
{
    protected Variable(INode node, IGraph graph) : base(node, graph) { }

    public static new Variable Wrap(INode node, IGraph graph) => node switch
    {
        Variable { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
