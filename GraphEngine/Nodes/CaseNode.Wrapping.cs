// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CaseNode : GraphWrapperNode
{
    protected CaseNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Body
    {
        get => this.Singular(CaseBody, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CaseBody, value);
    }

    public IList<ExpressionNode> TestValues => this.List(CaseTestValues, NodeMappings.From, ExpressionNode.Choose)!;

    internal static CaseNode Wrap(INode node, IGraph graph) => node switch
    {
        CaseNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static CaseNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
