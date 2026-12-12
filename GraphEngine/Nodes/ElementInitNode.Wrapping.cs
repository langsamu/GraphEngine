// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ElementInitNode : GraphWrapperNode
{
    protected ElementInitNode(INode node, IGraph graph) : base(node, graph) { }

    public MethodNode AddMethod
    {
        get => this.Singular(ElementInitAddMethod, MethodNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ElementInitAddMethod, value);
    }

    public IList<ExpressionNode> Arguments => this.List(ElementInitArguments, NodeMappings.From, ExpressionNode.Choose)!;

    internal static ElementInitNode Wrap(INode node, IGraph graph) => node switch
    {
        ElementInitNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ElementInitNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
