// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class MemberInit : Expression
{
    protected MemberInit(INode node, IGraph graph) : base(node, graph) { }

    public New NewExpression
    {
        get => this.Singular(MemberInitNewExpression, New.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberInitNewExpression, value);
    }

    public IList<BaseBind> Bindings => this.List(MemberInitBindings, NodeMappings.From, BaseBind.Choose)!;

    public static MemberInit Wrap(INode node, IGraph graph) => node switch
    {
        MemberInit { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
