// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Dynamic
{
    public override Linq.Expression LinqExpression =>
        Linq.Expression.Dynamic(
            Binder.SystemBinder,
            ReturnType.SystemType,
            Arguments.LinqExpressions());
}
