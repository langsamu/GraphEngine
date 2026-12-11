// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Binary : Expression
{
    protected Binary(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public Expression Left
    {
        get => this.Singular(BinaryLeft, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryLeft, value);
    }

    public Expression Right
    {
        get => this.Singular(BinaryRight, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryRight, value);
    }

    public ExpressionType ExpressionType
    {
        get => this.Singular(BinaryExpressionType, ExpressionType.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryExpressionType, value);
    }

    public Method? Method
    {
        get => this.Singular(BinaryMethod, Method.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryMethod, value);
    }

    public bool? LiftToNull
    {
        get => this.Singular(BinaryLiftToNull, ValueMappings.As<bool?>, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryLiftToNull, value);
    }

    public Lambda? Conversion
    {
        get => this.Singular(BinaryConversion, Lambda.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryConversion, value);
    }

    public static Binary Wrap(INode node, IGraph graph) => node switch
    {
        Binary { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
