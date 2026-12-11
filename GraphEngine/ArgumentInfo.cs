// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class ArgumentInfo(GraphWrapperNode node) : Node(node)
{
    internal CSharpArgumentInfo Info =>
        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null);

    internal static ArgumentInfo? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new ArgumentInfo(node)
    };
}
