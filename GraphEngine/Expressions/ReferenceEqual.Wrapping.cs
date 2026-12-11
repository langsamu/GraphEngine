// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ReferenceEqual : Binary
{
    protected ReferenceEqual(INode node, IGraph graph) : base(node, graph, Vocabulary.ReferenceEqual) { }

    public static new ReferenceEqual Wrap(INode node, IGraph graph) => node switch
    {
        ReferenceEqual { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
