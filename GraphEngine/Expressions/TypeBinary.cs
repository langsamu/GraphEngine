// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class TypeBinary(GraphWrapperNode node) : Expression(node)
{
    public ExpressionType ExpressionType
    {
        get => this.Singular(TypeBinaryExpressionType, ExpressionType.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpressionType, value);
    }

    public Expression Expression
    {
        get => this.Singular(TypeBinaryExpression, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpression, value);
    }

    public Type Type
    {
        get => this.Singular(TypeBinaryType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryType, value);
    }

    public override Linq.Expression LinqExpression => ExpressionType.LinqExpressionType switch
    {
        Linq.ExpressionType.TypeEqual => Linq.Expression.TypeEqual(Expression.LinqExpression, Type.SystemType),
        Linq.ExpressionType.TypeIs => Linq.Expression.TypeIs(Expression.LinqExpression, Type.SystemType),

        var unknown => throw new InvalidOperationException($"{unknown} is not binarytype"),
    };
}
