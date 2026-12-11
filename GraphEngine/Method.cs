// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Improve derivation
public class Method(NodeWithGraph node) : Member(node)
{
    public IList<Type> TypeArguments => this.List(MethodTypeArguments, Identity, Mapping(Type.Parse))!;

    public MethodInfo? ReflectionMethod => (Type.SystemType.GetMethod(Name), TypeArguments.Select(ta => ta.SystemType).ToArray()) switch
    {
        (var method, []) => method,

        ({ } method, var typeArguments) => method.MakeGenericMethod(typeArguments),

        _ => throw new InvalidOperationException($"Method {Name} not found on {Type.SystemType}.")
    };

    internal static new Method Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new Method(node)
    };
}
