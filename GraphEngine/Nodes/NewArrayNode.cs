// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class NewArrayNode
{
    protected delegate NewArrayExpression NewArrayExpressionFactory(Type type, IEnumerable<Expression> expressions);

    public override Expression LinqExpression => FactoryMethod(Type.SystemType, Expressions.LinqExpressions());

    protected abstract NewArrayExpressionFactory FactoryMethod { get; }
}
