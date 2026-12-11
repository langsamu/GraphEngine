// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ElementInit(GraphWrapperNode node) : Node(node)
{
    public Method AddMethod
    {
        get => this.Singular(ElementInitAddMethod, Method.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ElementInitAddMethod, value);
    }

    public IList<Expression> Arguments => this.List(ElementInitArguments, NodeMappings.From, Expression.Parse)!;

    internal static ElementInit? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new ElementInit(node)
    };
}
