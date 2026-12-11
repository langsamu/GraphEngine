// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ExpressionType(GraphWrapperNode node) : Node(node)
{
    internal static ExpressionType? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new(node)
    };
}
