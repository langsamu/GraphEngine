// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Condition : Expression
{
    protected Condition(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public Expression Test
    {
        get => this.Singular(ConditionTest, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionTest, value);
    }

    public Expression IfTrue
    {
        get => this.Singular(ConditionIfTrue, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfTrue, value);
    }

    public Expression IfFalse
    {
        get => this.Singular(ConditionIfFalse, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfFalse, value);
    }

    public Type? Type
    {
        get => this.Singular(ConditionType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(ConditionType, value);
    }

    public static Condition Wrap(INode node, IGraph graph) => node switch
    {
        Condition { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
