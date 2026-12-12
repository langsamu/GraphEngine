// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ListBindNode : BaseBindNode
{
    protected ListBindNode(INode node, IGraph graph) : base(node, graph, Vocabulary.ListBind) { }

    public IList<ElementInitNode> Initializers => this.List(ListBindInitializers, NodeMappings.From, ElementInitNode.Wrap)!;

    public static ListBindNode Wrap(INode node, IGraph graph) => node switch
    {
        ListBindNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
