// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Property(GraphWrapperNode node) : MemberAccess(node, Vocabulary.Property)
{
    public IList<Expression> Arguments => this.List(PropertyArguments, NodeMappings.From, Expression.Parse)!;

    public override Linq.Expression LinqExpression => this switch
    {
        Property { Arguments: { Count: > 0 } arguments, Expression.LinqExpression: { } expression } => Linq.Expression.Property(
            expression,
            Name,
            [.. arguments.LinqExpressions()]),

        Property { Arguments.Count: 0, Type: { } type } => Linq.Expression.Property(
            Expression?.LinqExpression,
            type.SystemType,
            Name),

        Property { Arguments.Count: 0, Expression.LinqExpression: { } expression } => Linq.Expression.Property(
            expression,
            Name),

        _ => throw new InvalidOperationException($"{this} needs an {nameof(Expression)}, or a {nameof(Type)} when it has no {nameof(Arguments)}.")
    };
}
