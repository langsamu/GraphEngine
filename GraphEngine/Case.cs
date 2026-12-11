// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Case
{
    public Linq.SwitchCase LinqSwitchCase => Linq.Expression.SwitchCase(Body.LinqExpression, TestValues.LinqExpressions());
}
