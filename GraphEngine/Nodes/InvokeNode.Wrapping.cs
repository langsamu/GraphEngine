// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class InvokeNode : ExpressionNode
{
    protected InvokeNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Expression
    {
        get => this.Singular(InvokeExpression, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(InvokeExpression, value);
    }

    public IList<ExpressionNode> Arguments => this.List(InvokeArguments, NodeMappings.From, ExpressionNode.Choose)!;

    public static InvokeNode Wrap(INode node, IGraph graph) => node switch
    {
        InvokeNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
