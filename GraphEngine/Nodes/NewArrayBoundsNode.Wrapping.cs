// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class NewArrayBoundsNode : NewArrayNode
{
    protected NewArrayBoundsNode(INode node, IGraph graph) : base(node, graph, NewArrayBounds) { }

    public static new NewArrayBoundsNode Wrap(INode node, IGraph graph) => node switch
    {
        NewArrayBoundsNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
