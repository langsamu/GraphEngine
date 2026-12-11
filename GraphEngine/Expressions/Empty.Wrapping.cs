// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Empty : Expression
{
    protected Empty(INode node, IGraph graph) : base(node, graph, Vocabulary.Empty) { }

    public static Empty Wrap(INode node, IGraph graph) => node switch
    {
        Empty { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
