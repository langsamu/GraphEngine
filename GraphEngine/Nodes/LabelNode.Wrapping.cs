// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LabelNode : ExpressionNode
{
    protected LabelNode(INode node, IGraph graph) : base(node, graph) { }

    public TargetNode Target
    {
        get => this.Singular(Vocabulary.LabelTarget, TargetNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(Vocabulary.LabelTarget, value);
    }

    public ExpressionNode? DefaultValue
    {
        get => this.Singular(LabelDefaultValue, Choose, throwWhenMore: true);

        set => this.OverwriteNullable(LabelDefaultValue, value);
    }

    public static new LabelNode Wrap(INode node, IGraph graph) => node switch
    {
        LabelNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
