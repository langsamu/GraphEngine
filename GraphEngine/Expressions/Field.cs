// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Field(GraphWrapperNode node) : MemberAccess(node, Vocabulary.Field)
{
    public override Linq.Expression LinqExpression => this switch
    {
        Field { Type: { } type } => Linq.Expression.Field(
            Expression?.LinqExpression,
            type.SystemType,
            Name),

        Field { Expression.LinqExpression: { } expression } => Linq.Expression.Field(
            expression,
            Name),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Type)} or an {nameof(Expression)}.")
    };
}
