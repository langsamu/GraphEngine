// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class NewArrayNode
{
    protected delegate Linq.NewArrayExpression NewArrayExpressionFactory(Type type, IEnumerable<Linq.Expression> expressions);

    public override Linq.Expression LinqExpression => FactoryMethod(Type.SystemType, Expressions.LinqExpressions());

    protected abstract NewArrayExpressionFactory FactoryMethod { get; }
}
