// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class Expression : Typed
{
    protected Expression(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    // TODO: Handle non-expressions, e.g. uri node = System.Uri, blank node = new object()
    public static Expression? Choose(GraphWrapperNode? node) => node switch
    {
        null => null,
        { NodeType: NodeType.Blank or NodeType.Uri } => ChooseResource(node),
        _ => throw new GraphEngineException($"unknown node type {node.NodeType} on node {node}")
    };
}
