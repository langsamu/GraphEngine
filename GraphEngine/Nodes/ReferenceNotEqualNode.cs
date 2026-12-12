// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ReferenceNotEqualNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.ReferenceNotEqual(Left.LinqExpression, Right.LinqExpression);
}
