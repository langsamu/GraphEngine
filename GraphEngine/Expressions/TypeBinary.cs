// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class TypeBinary(NodeWithGraph node) : Expression(node)
{
    public ExpressionType ExpressionType
    {
        get => this.Singular(TypeBinaryExpressionType, Mapping(ExpressionType.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpressionType, value);
    }

    public Expression Expression
    {
        get => this.Singular(TypeBinaryExpression, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpression, value);
    }

    public Type Type
    {
        get => this.Singular(TypeBinaryType, Mapping(Type.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryType, value);
    }

    public override Linq.Expression LinqExpression => ExpressionType.LinqExpressionType switch
    {
        Linq.ExpressionType.TypeEqual => Linq.Expression.TypeEqual(Expression.LinqExpression, Type.SystemType),
        Linq.ExpressionType.TypeIs => Linq.Expression.TypeIs(Expression.LinqExpression, Type.SystemType),

        var unknown => throw new InvalidOperationException($"{unknown} is not binarytype"),
    };
}
