// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class NewNode : ExpressionNode
{
    protected NewNode(INode node, IGraph graph) : base(node, graph) { }

    public IList<ExpressionNode> Arguments => this.List(NewArguments, NodeMappings.From, ExpressionNode.Choose)!;

    public TypeNode Type
    {
        get => this.Singular(NewType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(NewType, value);
    }

    internal static NewNode Wrap(INode node, IGraph graph) => node switch
    {
        NewNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static NewNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
