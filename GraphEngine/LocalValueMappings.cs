// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

internal static class LocalValueMappings
{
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

    internal static object? AsObject(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => node.AsObject()
    };

}
