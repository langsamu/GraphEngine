// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Constant(GraphWrapperNode node) : Expression(node)
{
    public object? Value
    {
        get => this.Singular(ConstantValue, AsObject, throwWhenMore: true);

        set => this.OverwriteNullable(ConstantValue, value, (v, g) => v.AsNode(g).In(g));
    }

    public Type? Type
    {
        get => this.Singular(ConstantType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(ConstantType, value);
    }

    public override Linq.Expression LinqExpression => Type switch
    {
        Type type => Linq.Expression.Constant(Value, type.SystemType),
        _ => Linq.Expression.Constant(Value)
    };
}
