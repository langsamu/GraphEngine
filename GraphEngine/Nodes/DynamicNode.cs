// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class DynamicNode
{
    public override Linq.Expression LinqExpression =>
        Linq.Expression.Dynamic(
            Binder.SystemBinder,
            ReturnType.SystemType,
            Arguments.LinqExpressions());
}
