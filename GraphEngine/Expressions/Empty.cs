// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Empty
{
    public override Linq.Expression LinqExpression => Linq.Expression.Empty();
}
