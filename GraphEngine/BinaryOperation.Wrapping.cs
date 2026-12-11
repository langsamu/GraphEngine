// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class BinaryOperation : Binder
{
    protected BinaryOperation(INode node, IGraph graph) : base(node, graph, Vocabulary.BinaryOperation) { }

    public static BinaryOperation Wrap(INode node, IGraph graph) => node switch
    {
        BinaryOperation { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
