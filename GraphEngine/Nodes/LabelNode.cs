// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LabelNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.Label(Target.LinqTarget, DefaultValue?.LinqExpression);
}
