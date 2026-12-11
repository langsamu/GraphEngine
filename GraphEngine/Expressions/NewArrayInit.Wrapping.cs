// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class NewArrayInit : NewArray
{
    protected NewArrayInit(INode node, IGraph graph) : base(node, graph, Vocabulary.NewArrayInit) { }

    public static NewArrayInit Wrap(INode node, IGraph graph) => node switch
    {
        NewArrayInit { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
