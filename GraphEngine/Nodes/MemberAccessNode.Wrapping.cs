// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class MemberAccessNode : ExpressionNode
{
    protected MemberAccessNode(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public ExpressionNode? Expression
    {
        get => this.Singular(MemberAccessExpression, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(MemberAccessExpression, value);
    }

    public string Name
    {
        get => this.Singular(MemberAccessName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberAccessName, value);
    }

    public TypeNode? Type
    {
        get => this.Singular(MemberAccessType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(MemberAccessType, value);
    }
}
