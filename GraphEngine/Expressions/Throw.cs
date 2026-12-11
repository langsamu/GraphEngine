// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Throw(GraphWrapperNode node, INode? type = default) : Expression(node, type)
{
    public Expression? Value
    {
        get => this.Singular(ThrowValue, Expression.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(ThrowValue, value);
    }

    public Type? Type
    {
        get => this.Singular(ThrowType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(ThrowType, value);
    }

    public override Linq.Expression LinqExpression =>
        Linq.Expression.Throw(
            Value?.LinqExpression,
            Type?.SystemType ?? typeof(void));
}
