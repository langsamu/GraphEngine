// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class ArrayAccess(GraphWrapperNode node) : Expression(node)
{
    public Expression Array
    {
        get => this.Singular(ArrayAccessArray, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayAccessArray, value);
    }

    public IList<Expression> Indexes => this.List(ArrayAccessIndexes, NodeMappings.From, Expression.Parse)!;

    public override Linq.Expression LinqExpression => Linq.Expression.ArrayAccess(Array.LinqExpression, Indexes.LinqExpressions());
}
