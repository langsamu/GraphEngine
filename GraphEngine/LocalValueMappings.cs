// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

internal static class LocalValueMappings
{
    // Missing upstream: a datatype-aware ValueMappings.As<T> that reads any integer literal into int when the value fits. ValueMappings.As<int> throws because integer literals are read as long.
    internal static int AsInt(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return default;
        }

        if (node.NodeType != NodeType.Literal)
        {
            throw new InvalidOperationException($"{node} is not literal node");
        }

        if (!int.TryParse(((ILiteralNode)node).Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
        {
            throw new InvalidOperationException($"{node} is not valid int");
        }

        return i;
    }

    // Missing upstream: the same datatype-aware reading, so that As<T> goes through the local AsObject and xsd:int reads as int.
    internal static T? As<T>(GraphWrapperNode? node) => node!.AsObject() switch
    {
        null => default,
        T typed => typed,
        var result => throw new InvalidCastException($"Cannot cast [{result}] to [{typeof(T)}]"),
    };

    // Missing upstream: the xsd:int and xsd:long cases. The upstream AsObject is internal and reads every integer literal as long.
    internal static object? AsObject(this GraphWrapperNode wrapper) => wrapper switch
    {
        ILiteralNode { NodeType: NodeType.Literal, DataType.AbsoluteUri: XmlSpecsHelper.XmlSchemaDataTypeInt, Value: var value } => int.Parse(value, CultureInfo.InvariantCulture),
        ILiteralNode { NodeType: NodeType.Literal, DataType.AbsoluteUri: XmlSpecsHelper.XmlSchemaDataTypeLong, Value: var value } => long.Parse(value, CultureInfo.InvariantCulture),
        _ => ValueMappings.As<object>(wrapper),
    };
}
