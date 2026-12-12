// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class SwitchNode : ExpressionNode
{
    protected SwitchNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode? Type
    {
        get => this.Singular(SwitchType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(SwitchType, value);
    }

    public ExpressionNode SwitchValue
    {
        get => this.Singular(SwitchSwitchValue, Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(SwitchSwitchValue, value);
    }

    public ExpressionNode? DeafultBody
    {
        get => this.Singular(SwitchDefaultBody, Choose, throwWhenMore: true);

        set => this.OverwriteNullable(SwitchDefaultBody, value);
    }

    public MethodNode? Comparison
    {
        get => this.Singular(SwitchComparison, MethodNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(SwitchComparison, value);
    }

    public IList<CaseNode> Cases => this.List(SwitchCases, NodeMappings.From, CaseNode.Wrap)!;

    public static new SwitchNode Wrap(INode node, IGraph graph) => node switch
    {
        SwitchNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
