// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BinaryNode : ExpressionNode
{
    protected BinaryNode(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public ExpressionNode Left
    {
        get => this.Singular(BinaryLeft, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryLeft, value);
    }

    public ExpressionNode Right
    {
        get => this.Singular(BinaryRight, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryRight, value);
    }

    public ExpressionTypeNode ExpressionType
    {
        get => this.Singular(BinaryExpressionType, ExpressionTypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BinaryExpressionType, value);
    }

    public MethodNode? Method
    {
        get => this.Singular(BinaryMethod, MethodNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryMethod, value);
    }

    public bool? LiftToNull
    {
        get => this.Singular(BinaryLiftToNull, ValueMappings.As<bool?>, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryLiftToNull, value);
    }

    public LambdaNode? Conversion
    {
        get => this.Singular(BinaryConversion, LambdaNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BinaryConversion, value);
    }

    public static BinaryNode Wrap(INode node, IGraph graph) => node switch
    {
        BinaryNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
