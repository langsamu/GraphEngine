// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ReferenceEqual
{
    public override Linq.Expression LinqExpression => Linq.Expression.ReferenceEqual(Left.LinqExpression, Right.LinqExpression);
}
