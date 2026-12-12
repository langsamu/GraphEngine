// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ParameterNode : ExpressionNode
{
    protected ParameterNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode Type
    {
        get => this.Singular(ParameterType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ParameterType, value);
    }

    public string? Name
    {
        get => this.Singular(ParameterName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(ParameterName, value);
    }

    public static new ParameterNode Wrap(INode node, IGraph graph) => node switch
    {
        ParameterNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ParameterNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
