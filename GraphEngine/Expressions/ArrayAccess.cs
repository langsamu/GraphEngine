// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ArrayAccess
{
    public override Linq.Expression LinqExpression => Linq.Expression.ArrayAccess(Array.LinqExpression, Indexes.LinqExpressions());
}
