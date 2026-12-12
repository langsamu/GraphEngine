// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArrayIndexNode
{
    public override Expression LinqExpression => Index switch
    {
        not null => Expression.ArrayIndex(Array.LinqExpression, Index.LinqExpression),
        _ => Expression.ArrayIndex(Array.LinqExpression, Indexes.LinqExpressions())
    };
}
