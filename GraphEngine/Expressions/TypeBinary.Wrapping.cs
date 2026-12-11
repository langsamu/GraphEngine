// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class TypeBinary(GraphWrapperNode node) : Expression(node)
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
}
