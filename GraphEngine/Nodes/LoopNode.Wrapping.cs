// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LoopNode : ExpressionNode
{
    protected LoopNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Body
    {
        get => this.Singular(LoopBody, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LoopBody, value);
    }

    public TargetNode? Break
    {
        get => this.Singular(LoopBreak, TargetNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(LoopBreak, value);
    }

    public TargetNode? Continue
    {
        get => this.Singular(LoopContinue, TargetNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(LoopContinue, value);
    }

    public static LoopNode Wrap(INode node, IGraph graph) => node switch
    {
        LoopNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
