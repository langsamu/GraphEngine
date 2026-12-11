// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class IfThen
{
    public override Linq.Expression LinqExpression => Linq.Expression.IfThen(Test.LinqExpression, IfTrue.LinqExpression);
}
