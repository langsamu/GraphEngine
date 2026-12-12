// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ListInitNode : ExpressionNode
{
    protected ListInitNode(INode node, IGraph graph) : base(node, graph) { }

    public NewNode NewExpression
    {
        get => this.Singular(ListInitNewExpression, NewNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ListInitNewExpression, value);
    }

    public IList<ElementInitNode> Initializers => this.List(ListInitInitializers, NodeMappings.From, ElementInitNode.Wrap)!;

    public static new ListInitNode Wrap(INode node, IGraph graph) => node switch
    {
        ListInitNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
