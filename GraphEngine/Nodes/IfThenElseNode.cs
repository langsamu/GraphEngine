// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class IfThenElseNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.IfThenElse(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression);
}
