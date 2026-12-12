// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class MethodNode : MemberNode
{
    protected MethodNode(INode node, IGraph graph) : base(node, graph) { }

    public IList<TypeNode> TypeArguments => this.List(MethodTypeArguments, NodeMappings.From, TypeNode.Wrap)!;

    internal static new MethodNode Wrap(INode node, IGraph graph) => node switch
    {
        MethodNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static new MethodNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
