// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TargetNode : GraphWrapperNode
{
    protected TargetNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode? Type
    {
        get => this.Singular(TargetType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(TargetType, value);
    }

    public string? Name
    {
        get => this.Singular(TargetName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(TargetName, value);
    }

    internal static TargetNode Wrap(INode node, IGraph graph) => node switch
    {
        TargetNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static TargetNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
