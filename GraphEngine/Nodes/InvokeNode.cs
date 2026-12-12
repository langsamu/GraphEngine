// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class InvokeNode
{
    public override Expression LinqExpression => Expression.Invoke(ExpressionNode.LinqExpression, Arguments.LinqExpressions());
}
