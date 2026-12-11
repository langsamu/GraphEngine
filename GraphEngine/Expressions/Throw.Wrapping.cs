// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Throw : Expression
{
    protected Throw(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public Expression? Value
    {
        get => this.Singular(ThrowValue, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(ThrowValue, value);
    }

    public Type? Type
    {
        get => this.Singular(ThrowType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(ThrowType, value);
    }

    public static Throw Wrap(INode node, IGraph graph) => node switch
    {
        Throw { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
