// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Target : GraphWrapperNode
{
    protected Target(INode node, IGraph graph) : base(node, graph) { }

    public Type? Type
    {
        get => this.Singular(TargetType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(TargetType, value);
    }

    public string? Name
    {
        get => this.Singular(TargetName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(TargetName, value);
    }

    internal static Target Wrap(INode node, IGraph graph) => node switch
    {
        Target { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Target? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
