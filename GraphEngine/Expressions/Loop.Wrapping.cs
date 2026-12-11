// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Loop : Expression
{
    protected Loop(INode node, IGraph graph) : base(node, graph) { }

    public Expression Body
    {
        get => this.Singular(LoopBody, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LoopBody, value);
    }

    public Target? Break
    {
        get => this.Singular(LoopBreak, Target.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(LoopBreak, value);
    }

    public Target? Continue
    {
        get => this.Singular(LoopContinue, Target.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(LoopContinue, value);
    }

    public static Loop Wrap(INode node, IGraph graph) => node switch
    {
        Loop { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
