// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Improve derivation
public class Method(GraphWrapperNode node) : Member(node)
{
    public IList<Type> TypeArguments => this.List(MethodTypeArguments, NodeMappings.From, Type.Parse)!;

    public MethodInfo? ReflectionMethod => (Type.SystemType.GetMethod(Name), TypeArguments.Select(ta => ta.SystemType).ToArray()) switch
    {
        (var method, []) => method,

        ({ } method, var typeArguments) => method.MakeGenericMethod(typeArguments),

        _ => throw new InvalidOperationException($"Method {Name} not found on {Type.SystemType}.")
    };

    internal static new Method? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Method(node)
    };
}
