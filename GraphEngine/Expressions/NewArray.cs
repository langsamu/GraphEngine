// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class NewArray
{
    protected delegate Linq.NewArrayExpression NewArrayExpressionFactory(System.Type type, IEnumerable<Linq.Expression> expressions);

    public override Linq.Expression LinqExpression => FactoryMethod(Type.SystemType, Expressions.LinqExpressions());

    protected abstract NewArrayExpressionFactory FactoryMethod { get; }
}
