// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class NewArrayInitNode : NewArrayNode
{
    protected NewArrayInitNode(INode node, IGraph graph) : base(node, graph, Vocabulary.NewArrayInit) { }

    public static NewArrayInitNode Wrap(INode node, IGraph graph) => node switch
    {
        NewArrayInitNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
