// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Constant
{
    public override Linq.Expression LinqExpression => Type switch
    {
        Type type => Linq.Expression.Constant(Value, type.SystemType),
        _ => Linq.Expression.Constant(Value)
    };
}
