// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class MemberBindNode : BaseBindNode
{
    protected MemberBindNode(INode node, IGraph graph) : base(node, graph, MemberBind) { }

    public IList<BaseBindNode> Bindings => this.List(MemberBindBindings, NodeMappings.From, Choose)!;

    public static new MemberBindNode Wrap(INode node, IGraph graph) => node switch
    {
        MemberBindNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
