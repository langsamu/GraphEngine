// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Type(GraphWrapperNode node) : Node(node)
{
    public string Name
    {
        get => this.Singular(TypeName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeName, value);
    }

    public IList<Type> Arguments => this.List(TypeArguments, NodeMappings.From, Parse)!;

    internal static Type? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Type(node)
    };
}
