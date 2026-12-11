// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests.Ontology;

public partial class PropertyNode : ResourceNode
{
    protected PropertyNode(INode node, IGraph graph) : base(node, graph) { }

    public ISet<ClassNode> Domains => this.Objects(Vocabulary.RdfsDomain, NodeMappings.From, ClassNode.Wrap);

    public ISet<ResourceNode> Ranges => this.Objects(Vocabulary.RdfsRange, NodeMappings.From, ResourceNode.Wrap);

    internal static new PropertyNode Wrap(INode node, IGraph graph) => node switch
    {
        PropertyNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static new PropertyNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
