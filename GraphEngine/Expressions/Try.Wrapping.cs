// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Try : Expression
{
    protected Try(INode node, IGraph graph) : base(node, graph) { }

    public Type? Type
    {
        get => this.Singular(TryType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(TryType, value);
    }

    public Expression Body
    {
        get => this.Singular(TryBody, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TryBody, value);
    }

    public Expression? Finally
    {
        get => this.Singular(TryFinally, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(TryFinally, value);
    }

    public Expression? Fault
    {
        get => this.Singular(TryFault, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(TryFault, value);
    }

    public IList<Catch> Handlers => this.List(TryHandlers, NodeMappings.From, Catch.Wrap)!;

    public static Try Wrap(INode node, IGraph graph) => node switch
    {
        Try { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
