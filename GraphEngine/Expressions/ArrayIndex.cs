// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class ArrayIndex(GraphWrapperNode node) : Expression(node)
{
    public Expression Array
    {
        get => this.Singular(ArrayIndexArray, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayIndexArray, value);
    }

    public Expression? Index
    {
        get => this.Singular(ArrayIndexIndex, Expression.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(ArrayIndexIndex, value);
    }

    public IList<Expression> Indexes => this.List(ArrayIndexIndexes, NodeMappings.From, Expression.Parse)!;

    public override Linq.Expression LinqExpression => Index switch
    {
        not null => Linq.Expression.ArrayIndex(Array.LinqExpression, Index.LinqExpression),
        _ => Linq.Expression.ArrayIndex(Array.LinqExpression, Indexes.LinqExpressions())
    };
}
