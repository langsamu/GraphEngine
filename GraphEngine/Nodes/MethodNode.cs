// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

// TODO: Improve derivation
public partial class MethodNode
{
    public MethodInfo? ReflectionMethod => (Type.SystemType.GetMethod(Name), TypeArguments.Select(ta => ta.SystemType).ToArray()) switch
    {
        (var method, []) => method,

        ({ } method, var typeArguments) => method.MakeGenericMethod(typeArguments),

        _ => throw new InvalidOperationException($"Method {Name} not found on {Type.SystemType}.")
    };
}
