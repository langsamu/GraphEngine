// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypeBinaryNode
{
    public override Expression LinqExpression => ExpressionTypeNode.LinqExpressionType switch
    {
        ExpressionType.TypeEqual => Expression.TypeEqual(ExpressionNode.LinqExpression, Type.SystemType),
        ExpressionType.TypeIs => Expression.TypeIs(ExpressionNode.LinqExpression, Type.SystemType),

        var unknown => throw new InvalidOperationException($"Unknown expression type {unknown}"),
    };
}
