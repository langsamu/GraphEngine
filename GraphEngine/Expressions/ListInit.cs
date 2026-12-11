// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Add overloads
public partial class ListInit
{
    public override Linq.Expression LinqExpression =>
        Linq.Expression.ListInit(
            NewExpression.LinqNewExpression,
            from i in Initializers select i.LinqElementInit);
}
