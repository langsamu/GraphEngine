// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Switch
{
    public override Linq.Expression LinqExpression => Linq.Expression.Switch(Type?.SystemType, SwitchValue.LinqExpression, DeafultBody?.LinqExpression, Comparison?.ReflectionMethod, Cases.Select(@case => @case.LinqSwitchCase));
}
