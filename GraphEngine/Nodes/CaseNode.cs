// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CaseNode
{
    public Linq.SwitchCase LinqSwitchCase => Linq.Expression.SwitchCase(Body.LinqExpression, TestValues.LinqExpressions());
}
