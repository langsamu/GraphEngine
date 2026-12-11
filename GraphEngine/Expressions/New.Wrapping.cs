// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class New : Expression
{
    protected New(INode node, IGraph graph) : base(node, graph) { }

    public IList<Expression> Arguments => this.List(NewArguments, NodeMappings.From, Expression.Choose)!;

    public Type Type
    {
        get => this.Singular(NewType, Type.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(NewType, value);
    }

    internal static New Wrap(INode node, IGraph graph) => node switch
    {
        New { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static New? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
