// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ArgumentInfo(GraphWrapperNode node) : Node(node)
{
    internal static ArgumentInfo? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new ArgumentInfo(node)
    };
}
