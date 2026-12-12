// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class FieldNode
{
    public override Expression LinqExpression => this switch
    {
        FieldNode { Type: { } type } => Expression.Field(
            ExpressionNode?.LinqExpression,
            type.SystemType,
            Name),

        FieldNode { ExpressionNode.LinqExpression: { } expression } => Expression.Field(
            expression,
            Name),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Type)} or an {nameof(ExpressionNode)}.")
    };
}
