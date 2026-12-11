// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ListInit : Expression
{
    protected ListInit(INode node, IGraph graph) : base(node, graph) { }

    public New NewExpression
    {
        get => this.Singular(ListInitNewExpression, New.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ListInitNewExpression, value);
    }

    public IList<ElementInit> Initializers => this.List(ListInitInitializers, NodeMappings.From, ElementInit.Wrap)!;

    public static ListInit Wrap(INode node, IGraph graph) => node switch
    {
        ListInit { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
