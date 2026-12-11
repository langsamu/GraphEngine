// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Unary : Expression
{
    protected Unary(INode node, IGraph graph) : base(node, graph) { }

    public Expression Operand
    {
        get => this.Singular(UnaryOperand, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryOperand, value);
    }

    public Type? Type
    {
        get => this.Singular(UnaryType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(UnaryType, value);
    }

    public ExpressionType ExpressionType
    {
        get => this.Singular(UnaryExpressionType, ExpressionType.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryExpressionType, value);
    }

    public Method? Method
    {
        get => this.Singular(UnaryMethod, Method.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(UnaryMethod, value);
    }

    public static Unary Wrap(INode node, IGraph graph) => node switch
    {
        Unary { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
