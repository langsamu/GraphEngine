// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

// TODO: Add overloads
public partial class ListInitNode
{
    public override Linq.Expression LinqExpression =>
        Linq.Expression.ListInit(
            NewExpression.LinqNewExpression,
            from i in Initializers select i.LinqElementInit);
}
