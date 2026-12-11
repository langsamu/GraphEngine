// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class ArrayAccess(NodeWithGraph node) : Expression(node)
{
    public Expression Array
    {
        get => this.Singular(ArrayAccessArray, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayAccessArray, value);
    }

    public IList<Expression> Indexes => this.List(ArrayAccessIndexes, Identity, Mapping(Expression.Parse))!;

    public override Linq.Expression LinqExpression => Linq.Expression.ArrayAccess(Array.LinqExpression, Indexes.LinqExpressions());
}
