// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public class RethrowNode : ThrowNode
{
    protected RethrowNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Rethrow) { }

    public static new RethrowNode Wrap(INode node, IGraph graph) => node switch
    {
        RethrowNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
