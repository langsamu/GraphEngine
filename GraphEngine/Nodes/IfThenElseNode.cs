// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class IfThenElseNode
{
    public override Expression LinqExpression => Expression.IfThenElse(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression);
}
