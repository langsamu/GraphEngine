// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class InvokeNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.Invoke(Expression.LinqExpression, Arguments.LinqExpressions());
}
