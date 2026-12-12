// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ThrowNode : ExpressionNode
{
    protected ThrowNode(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public ExpressionNode? Value
    {
        get => this.Singular(ThrowValue, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(ThrowValue, value);
    }

    public TypeNode? Type
    {
        get => this.Singular(ThrowType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(ThrowType, value);
    }

    public static ThrowNode Wrap(INode node, IGraph graph) => node switch
    {
        ThrowNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
