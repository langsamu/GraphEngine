// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Unary(GraphWrapperNode node) : Expression(node)
{
    public Expression Operand
    {
        get => this.Singular(UnaryOperand, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryOperand, value);
    }

    public Type? Type
    {
        get => this.Singular(UnaryType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(UnaryType, value);
    }

    public ExpressionType ExpressionType
    {
        get => this.Singular(UnaryExpressionType, ExpressionType.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryExpressionType, value);
    }

    public Method? Method
    {
        get => this.Singular(UnaryMethod, Method.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(UnaryMethod, value);
    }
}
