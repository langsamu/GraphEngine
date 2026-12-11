// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Dynamic(GraphWrapperNode node) : Expression(node)
{
    public Binder Binder
    {
        get => this.Singular(DynamicBinder, Binder.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicBinder, value);
    }

    public Type ReturnType
    {
        get => this.Singular(DynamicReturnType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicReturnType, value);
    }

    public IList<Expression> Arguments => this.List(DynamicArguments, NodeMappings.From, Expression.Parse)!;
}
