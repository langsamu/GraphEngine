// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Invoke(NodeWithGraph node) : Expression(node)
{
    public Expression Expression
    {
        get => this.Singular(InvokeExpression, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(InvokeExpression, value);
    }

    public IList<Expression> Arguments => this.List(InvokeArguments, Identity, Mapping(Expression.Parse))!;

    public override Linq.Expression LinqExpression => Linq.Expression.Invoke(Expression.LinqExpression, Arguments.LinqExpressions());
}
