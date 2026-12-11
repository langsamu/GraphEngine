// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class RuntimeVariables
{
    public override Linq.Expression LinqExpression => Linq.Expression.RuntimeVariables(from e in Variables select e.LinqParameter);
}
