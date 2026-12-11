// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Default(GraphWrapperNode node) : Expression(node)
{
    public Type Type
    {
        get => this.Singular(DefaultType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DefaultType, value);
    }

    public override Linq.Expression LinqExpression => Linq.Expression.Default(Type.SystemType);
}
