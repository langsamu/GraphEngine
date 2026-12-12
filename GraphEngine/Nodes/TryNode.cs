// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TryNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.MakeTry(
        Type?.SystemType,
        Body.LinqExpression,
        Finally?.LinqExpression,
        Fault?.LinqExpression,
        from h in Handlers select h.LinqCatchBlock);
}
