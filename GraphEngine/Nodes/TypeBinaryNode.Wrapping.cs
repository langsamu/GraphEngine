// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypeBinaryNode : ExpressionNode
{
    protected TypeBinaryNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionTypeNode ExpressionType
    {
        get => this.Singular(TypeBinaryExpressionType, ExpressionTypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpressionType, value);
    }

    public ExpressionNode Expression
    {
        get => this.Singular(TypeBinaryExpression, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpression, value);
    }

    public TypeNode Type
    {
        get => this.Singular(TypeBinaryType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryType, value);
    }

    public static TypeBinaryNode Wrap(INode node, IGraph graph) => node switch
    {
        TypeBinaryNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
