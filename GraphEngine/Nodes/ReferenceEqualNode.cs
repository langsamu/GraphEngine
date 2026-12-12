// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ReferenceEqualNode
{
    public override Expression LinqExpression => Expression.ReferenceEqual(Left.LinqExpression, Right.LinqExpression);
}
