// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class IfThenElse
{
    public override Linq.Expression LinqExpression => Linq.Expression.IfThenElse(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression);
}
