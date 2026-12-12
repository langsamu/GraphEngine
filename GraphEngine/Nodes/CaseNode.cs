// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CaseNode
{
    public SwitchCase LinqSwitchCase => Expression.SwitchCase(Body.LinqExpression, TestValues.LinqExpressions());
}
