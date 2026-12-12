// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BlockNode : ExpressionNode
{
    protected BlockNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode? Type
    {
        get => this.Singular(BlockType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BlockType, value);
    }

    public IList<ExpressionNode> Expressions => this.List(BlockExpressions, NodeMappings.From, ExpressionNode.Choose)!;

    public IList<ParameterNode> Variables => this.List(BlockVariables, NodeMappings.From, ParameterNode.Wrap)!;

    public static BlockNode Wrap(INode node, IGraph graph) => node switch
    {
        BlockNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
