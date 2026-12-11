// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Label : Expression
{
    protected Label(INode node, IGraph graph) : base(node, graph) { }

    public Target Target
    {
        get => this.Singular(LabelTarget, Target.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LabelTarget, value);
    }

    public Expression? DefaultValue
    {
        get => this.Singular(LabelDefaultValue, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(LabelDefaultValue, value);
    }

    public static Label Wrap(INode node, IGraph graph) => node switch
    {
        Label { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
