// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ReferenceNotEqual : Binary
{
    protected ReferenceNotEqual(INode node, IGraph graph) : base(node, graph, Vocabulary.ReferenceNotEqual) { }

    public static new ReferenceNotEqual Wrap(INode node, IGraph graph) => node switch
    {
        ReferenceNotEqual { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
