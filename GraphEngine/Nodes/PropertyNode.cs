// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class PropertyNode
{
    public override Expression LinqExpression => this switch
    {
        PropertyNode { Arguments: { Count: > 0 } arguments, ExpressionNode.LinqExpression: { } expression } => Expression.Property(
            expression,
            Name,
            [.. arguments.LinqExpressions()]),

        PropertyNode { Arguments.Count: 0, Type: { } type } => Expression.Property(
            ExpressionNode?.LinqExpression,
            type.SystemType,
            Name),

        PropertyNode { Arguments.Count: 0, ExpressionNode.LinqExpression: { } expression } => Expression.Property(
            expression,
            Name),

        _ => throw new InvalidOperationException($"{this} needs an {nameof(ExpressionNode)}, or a {nameof(Type)} when it has no {nameof(Arguments)}.")
    };
}
