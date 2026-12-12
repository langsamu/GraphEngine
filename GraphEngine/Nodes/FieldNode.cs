// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class FieldNode
{
    public override Linq.Expression LinqExpression => this switch
    {
        FieldNode { Type: { } type } => Linq.Expression.Field(
            Expression?.LinqExpression,
            type.SystemType,
            Name),

        FieldNode { Expression.LinqExpression: { } expression } => Linq.Expression.Field(
            expression,
            Name),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Type)} or an {nameof(Expression)}.")
    };
}
