// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Label
{
    public override Linq.Expression LinqExpression => Linq.Expression.Label(Target.LinqTarget, DefaultValue?.LinqExpression);
}
