// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class TypeBinary : Expression
{
    protected TypeBinary(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionType ExpressionType
    {
        get => this.Singular(TypeBinaryExpressionType, ExpressionType.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpressionType, value);
    }

    public Expression Expression
    {
        get => this.Singular(TypeBinaryExpression, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpression, value);
    }

    public Type Type
    {
        get => this.Singular(TypeBinaryType, Type.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryType, value);
    }

    public static TypeBinary Wrap(INode node, IGraph graph) => node switch
    {
        TypeBinary { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
