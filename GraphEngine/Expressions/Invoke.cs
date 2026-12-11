// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Invoke
{
    public override Linq.Expression LinqExpression => Linq.Expression.Invoke(Expression.LinqExpression, Arguments.LinqExpressions());
}
