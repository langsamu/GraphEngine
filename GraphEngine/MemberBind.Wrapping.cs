// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class MemberBind : BaseBind
{
    protected MemberBind(INode node, IGraph graph) : base(node, graph, Vocabulary.MemberBind) { }

    public IList<BaseBind> Bindings => this.List(MemberBindBindings, NodeMappings.From, BaseBind.Choose)!;

    public static MemberBind Wrap(INode node, IGraph graph) => node switch
    {
        MemberBind { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
