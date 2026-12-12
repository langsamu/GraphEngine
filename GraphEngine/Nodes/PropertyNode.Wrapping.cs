// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class PropertyNode : MemberAccessNode
{
    protected PropertyNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Property) { }

    public IList<ExpressionNode> Arguments => this.List(PropertyArguments, NodeMappings.From, ExpressionNode.Choose)!;

    public static PropertyNode Wrap(INode node, IGraph graph) => node switch
    {
        PropertyNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
