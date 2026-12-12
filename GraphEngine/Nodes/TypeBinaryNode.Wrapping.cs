// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypeBinaryNode : ExpressionNode
{
    protected TypeBinaryNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionTypeNode ExpressionTypeNode
    {
        get => this.Singular(TypeBinaryExpressionType, ExpressionTypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryExpressionType, value);
    }

    public ExpressionNode ExpressionNode
    {
        get => this.Singular(Vocabulary.TypeBinaryExpression, Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(Vocabulary.TypeBinaryExpression, value);
    }

    public TypeNode Type
    {
        get => this.Singular(TypeBinaryType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeBinaryType, value);
    }

    public static new TypeBinaryNode Wrap(INode node, IGraph graph) => node switch
    {
        TypeBinaryNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
