// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class NewArrayBoundsNode : NewArrayNode
{
    protected NewArrayBoundsNode(INode node, IGraph graph) : base(node, graph, Vocabulary.NewArrayBounds) { }

    public static NewArrayBoundsNode Wrap(INode node, IGraph graph) => node switch
    {
        NewArrayBoundsNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
