// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class BaseGotoNode : ExpressionNode
{
    protected BaseGotoNode(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public TargetNode Target
    {
        get => this.Singular(GotoTarget, TargetNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(GotoTarget, value);
    }

    public TypeNode? Type
    {
        get => this.Singular(GotoType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(GotoType, value);
    }

    public ExpressionNode? Value
    {
        get => this.Singular(GotoValue, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(GotoValue, value);
    }
}
