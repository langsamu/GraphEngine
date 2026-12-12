// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArrayAccessNode
{
    public override Expression LinqExpression => Expression.ArrayAccess(Array.LinqExpression, Indexes.LinqExpressions());
}
