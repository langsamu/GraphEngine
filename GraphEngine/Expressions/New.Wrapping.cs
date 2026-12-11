// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class New(GraphWrapperNode node) : Expression(node)
{
    public IList<Expression> Arguments => this.List(NewArguments, NodeMappings.From, Expression.Parse)!;

    public Type Type
    {
        get => this.Singular(NewType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(NewType, value);
    }

    internal static new New? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new New(node)
    };
}
