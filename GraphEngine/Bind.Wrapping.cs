// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Bind : BaseBind
{
    protected Bind(INode node, IGraph graph) : base(node, graph, Vocabulary.Bind) { }

    public Expression Expression
    {
        get => this.Singular(BindExpression, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BindExpression, value);
    }

    public static Bind Wrap(INode node, IGraph graph) => node switch
    {
        Bind { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
