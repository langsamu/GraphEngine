// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ConditionNode : ExpressionNode
{
    protected ConditionNode(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public ExpressionNode Test
    {
        get => this.Singular(ConditionTest, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionTest, value);
    }

    public ExpressionNode IfTrue
    {
        get => this.Singular(ConditionIfTrue, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfTrue, value);
    }

    public ExpressionNode IfFalse
    {
        get => this.Singular(ConditionIfFalse, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfFalse, value);
    }

    public TypeNode? Type
    {
        get => this.Singular(ConditionType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(ConditionType, value);
    }

    public static ConditionNode Wrap(INode node, IGraph graph) => node switch
    {
        ConditionNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
