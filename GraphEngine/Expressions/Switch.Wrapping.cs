// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Switch : Expression
{
    protected Switch(INode node, IGraph graph) : base(node, graph) { }

    public Type? Type
    {
        get => this.Singular(SwitchType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(SwitchType, value);
    }

    public Expression SwitchValue
    {
        get => this.Singular(SwitchSwitchValue, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(SwitchSwitchValue, value);
    }

    public Expression? DeafultBody
    {
        get => this.Singular(SwitchDefaultBody, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(SwitchDefaultBody, value);
    }

    public Method? Comparison
    {
        get => this.Singular(SwitchComparison, Method.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(SwitchComparison, value);
    }

    public IList<Case> Cases => this.List(SwitchCases, NodeMappings.From, Case.Wrap)!;

    public static Switch Wrap(INode node, IGraph graph) => node switch
    {
        Switch { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
