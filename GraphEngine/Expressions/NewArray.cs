// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract class NewArray(GraphWrapperNode node, INode type) : Expression(node, type)
{
    protected delegate Linq.NewArrayExpression NewArrayExpressionFactory(System.Type type, IEnumerable<Linq.Expression> expressions);

    public Type Type
    {
        get => this.Singular(NewArrayType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(NewArrayType, value);
    }

    public IList<Expression> Expressions => this.List(NewArrayExpressions, NodeMappings.From, Expression.Parse)!;

    public override Linq.Expression LinqExpression => FactoryMethod(Type.SystemType, Expressions.LinqExpressions());

    protected abstract NewArrayExpressionFactory FactoryMethod { get; }
}
