// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ConditionNode : ExpressionNode
{
    protected ConditionNode(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public ExpressionNode Test
    {
        get => this.Singular(ConditionTest, Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionTest, value);
    }

    public ExpressionNode IfTrue
    {
        get => this.Singular(ConditionIfTrue, Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfTrue, value);
    }

    public ExpressionNode IfFalse
    {
        get => this.Singular(ConditionIfFalse, Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfFalse, value);
    }

    public TypeNode? Type
    {
        get => this.Singular(ConditionType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(ConditionType, value);
    }

    public static new ConditionNode Wrap(INode node, IGraph graph) => node switch
    {
        ConditionNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
