// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArrayAccessNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.ArrayAccess(Array.LinqExpression, Indexes.LinqExpressions());
}
