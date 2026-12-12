// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class IfThenNode
{
    public override Expression LinqExpression => Expression.IfThen(Test.LinqExpression, IfTrue.LinqExpression);
}
