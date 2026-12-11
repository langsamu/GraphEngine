// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Condition
{
    public override Linq.Expression LinqExpression => Type switch
    {
        Type type => Linq.Expression.Condition(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression, type.SystemType),
        _ => Linq.Expression.Condition(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression)
    };
}
