// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypeBinaryNode
{
    public override Linq.Expression LinqExpression => ExpressionType.LinqExpressionType switch
    {
        Linq.ExpressionType.TypeEqual => Linq.Expression.TypeEqual(Expression.LinqExpression, Type.SystemType),
        Linq.ExpressionType.TypeIs => Linq.Expression.TypeIs(Expression.LinqExpression, Type.SystemType),

        var unknown => throw new InvalidOperationException($"{unknown} is not binarytype"),
    };
}
