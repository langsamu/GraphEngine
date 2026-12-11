// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Method(GraphWrapperNode node) : Member(node)
{
    public IList<Type> TypeArguments => this.List(MethodTypeArguments, NodeMappings.From, Type.Parse)!;

    internal static new Method? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Method(node)
    };
}
