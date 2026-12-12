// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LabelNode : ExpressionNode
{
    protected LabelNode(INode node, IGraph graph) : base(node, graph) { }

    public TargetNode Target
    {
        get => this.Singular(LabelTarget, TargetNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LabelTarget, value);
    }

    public ExpressionNode? DefaultValue
    {
        get => this.Singular(LabelDefaultValue, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(LabelDefaultValue, value);
    }

    public static LabelNode Wrap(INode node, IGraph graph) => node switch
    {
        LabelNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
