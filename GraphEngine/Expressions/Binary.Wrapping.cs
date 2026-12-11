// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Binary(GraphWrapperNode node, INode? type = default) : Expression(node, type)
{
    public Expression Left
    {
        get => this.Singular(BinaryLeft, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryLeft, value);
    }

    public Expression Right
    {
        get => this.Singular(BinaryRight, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryRight, value);
    }

    public ExpressionType ExpressionType
    {
        get => this.Singular(BinaryExpressionType, ExpressionType.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryExpressionType, value);
    }

    public Method? Method
    {
        get => this.Singular(BinaryMethod, Method.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryMethod, value);
    }

    public bool? LiftToNull
    {
        get => this.Singular(BinaryLiftToNull, ValueMappings.As<bool?>, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryLiftToNull, value);
    }

    public Lambda? Conversion
    {
        get => this.Singular(BinaryConversion, Lambda.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryConversion, value);
    }
}
