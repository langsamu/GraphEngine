// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ConstantNode : ExpressionNode
{
    protected ConstantNode(INode node, IGraph graph) : base(node, graph) { }

    public object? Value
    {
        get => this.Singular(ConstantValue, LocalValueMappings.AsObject, throwWhenMore: true);

        set => this.OverwriteNullable(ConstantValue, value, (v, g) => v.AsNode(g).In(g));
    }

    public TypeNode? Type
    {
        get => this.Singular(ConstantType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(ConstantType, value);
    }

    public static new ConstantNode Wrap(INode node, IGraph graph) => node switch
    {
        ConstantNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
