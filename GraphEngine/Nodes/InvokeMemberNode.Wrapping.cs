// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class InvokeMemberNode : BinderNode
{
    protected InvokeMemberNode(INode node, IGraph graph) : base(node, graph, Vocabulary.InvokeMember) { }

    public static InvokeMemberNode Wrap(INode node, IGraph graph) => node switch
    {
        InvokeMemberNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
