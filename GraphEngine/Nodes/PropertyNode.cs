// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class PropertyNode
{
    public override Linq.Expression LinqExpression => this switch
    {
        PropertyNode { Arguments: { Count: > 0 } arguments, Expression.LinqExpression: { } expression } => Linq.Expression.Property(
            expression,
            Name,
            [.. arguments.LinqExpressions()]),

        PropertyNode { Arguments.Count: 0, Type: { } type } => Linq.Expression.Property(
            Expression?.LinqExpression,
            type.SystemType,
            Name),

        PropertyNode { Arguments.Count: 0, Expression.LinqExpression: { } expression } => Linq.Expression.Property(
            expression,
            Name),

        _ => throw new InvalidOperationException($"{this} needs an {nameof(Expression)}, or a {nameof(Type)} when it has no {nameof(Arguments)}.")
    };
}
