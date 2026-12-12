// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class RuntimeVariablesNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.RuntimeVariables(from e in Variables select e.LinqParameter);
}
