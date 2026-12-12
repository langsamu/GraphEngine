// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class DynamicNode
{
    public override Expression LinqExpression =>
        Expression.Dynamic(
            Binder.SystemBinder,
            ReturnType.SystemType,
            Arguments.LinqExpressions());
}
