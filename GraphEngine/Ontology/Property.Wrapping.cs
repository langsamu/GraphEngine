// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public partial class Property : Resource
{
    protected Property(INode node, IGraph graph) : base(node, graph) { }

    public ISet<Class> Domains => this.Objects(Vocabulary.RdfsDomain, NodeMappings.From, Class.Wrap);

    public ISet<Resource> Ranges => this.Objects(Vocabulary.RdfsRange, NodeMappings.From, Resource.Wrap);

    internal static new Property Wrap(INode node, IGraph graph) => node switch
    {
        Property { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static new Property? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
