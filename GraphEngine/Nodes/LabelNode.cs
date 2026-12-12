// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LabelNode
{
    public override Expression LinqExpression => Expression.Label(Target.LinqTarget, DefaultValue?.LinqExpression);
}
