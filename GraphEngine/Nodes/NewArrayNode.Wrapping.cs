// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class NewArrayNode : ExpressionNode
{
    protected NewArrayNode(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public TypeNode Type
    {
        get => this.Singular(NewArrayType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(NewArrayType, value);
    }

    public IList<ExpressionNode> Expressions => this.List(NewArrayExpressions, NodeMappings.From, ExpressionNode.Choose)!;
}
