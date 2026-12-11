// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Type(GraphWrapperNode node) : Node(node)
{
    public string Name
    {
        get => this.Singular(TypeName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeName, value);
    }

    public IList<Type> Arguments => this.List(TypeArguments, NodeMappings.From, Parse)!;

    public System.Type SystemType
    {
        get
        {
            var t = System.Type.GetType(Name) ?? throw new InvalidOperationException($"Type {Name} not found.");

            if (t.IsGenericTypeDefinition)
            {
                return t.MakeGenericType([.. Arguments.Select(arg => arg.SystemType)]);
            }

            return t;
        }
    }

    internal static Type? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Type(node)
    };
}
