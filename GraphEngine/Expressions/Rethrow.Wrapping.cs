// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Rethrow : Throw
{
    protected Rethrow(INode node, IGraph graph) : base(node, graph, Vocabulary.Rethrow) { }

    public static new Rethrow Wrap(INode node, IGraph graph) => node switch
    {
        Rethrow { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
