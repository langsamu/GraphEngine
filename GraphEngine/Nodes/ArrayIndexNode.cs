// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArrayIndexNode
{
    public override Linq.Expression LinqExpression => Index switch
    {
        not null => Linq.Expression.ArrayIndex(Array.LinqExpression, Index.LinqExpression),
        _ => Linq.Expression.ArrayIndex(Array.LinqExpression, Indexes.LinqExpressions())
    };
}
