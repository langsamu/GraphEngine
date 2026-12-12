// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class InvokeNode : ExpressionNode
{
    protected InvokeNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode ExpressionNode
    {
        get => this.Singular(InvokeExpression, Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(InvokeExpression, value);
    }

    public IList<ExpressionNode> Arguments => this.List(InvokeArguments, NodeMappings.From, Choose)!;

    public static new InvokeNode Wrap(INode node, IGraph graph) => node switch
    {
        InvokeNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
