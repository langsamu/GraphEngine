// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ReferenceNotEqual
{
    public override Linq.Expression LinqExpression => Linq.Expression.ReferenceNotEqual(Left.LinqExpression, Right.LinqExpression);
}
