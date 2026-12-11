// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class NewArrayBounds : NewArray
{
    protected NewArrayBounds(INode node, IGraph graph) : base(node, graph, Vocabulary.NewArrayBounds) { }

    public static NewArrayBounds Wrap(INode node, IGraph graph) => node switch
    {
        NewArrayBounds { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
