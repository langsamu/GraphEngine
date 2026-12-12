// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BindNode : BaseBindNode
{
    protected BindNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Bind) { }

    public ExpressionNode Expression
    {
        get => this.Singular(BindExpression, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BindExpression, value);
    }

    public static BindNode Wrap(INode node, IGraph graph) => node switch
    {
        BindNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
