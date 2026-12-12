// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class UnaryNode : ExpressionNode
{
    protected UnaryNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Operand
    {
        get => this.Singular(UnaryOperand, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryOperand, value);
    }

    public TypeNode? Type
    {
        get => this.Singular(UnaryType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(UnaryType, value);
    }

    public ExpressionTypeNode ExpressionType
    {
        get => this.Singular(UnaryExpressionType, ExpressionTypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryExpressionType, value);
    }

    public MethodNode? Method
    {
        get => this.Singular(UnaryMethod, MethodNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(UnaryMethod, value);
    }

    public static UnaryNode Wrap(INode node, IGraph graph) => node switch
    {
        UnaryNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
