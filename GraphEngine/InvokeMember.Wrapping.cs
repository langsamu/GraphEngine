// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class InvokeMember : Binder
{
    protected InvokeMember(INode node, IGraph graph) : base(node, graph, Vocabulary.InvokeMember) { }

    public static InvokeMember Wrap(INode node, IGraph graph) => node switch
    {
        InvokeMember { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
