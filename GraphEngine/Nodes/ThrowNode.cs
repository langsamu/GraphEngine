// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ThrowNode
{
    public override Expression LinqExpression =>
        Expression.Throw(
            Value?.LinqExpression,
            Type?.SystemType ?? typeof(void));
}
