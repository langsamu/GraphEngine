// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ThrowNode
{
    public override Linq.Expression LinqExpression =>
        Linq.Expression.Throw(
            Value?.LinqExpression,
            Type?.SystemType ?? typeof(void));
}
