// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public partial class Property(GraphWrapperNode node) : Resource(node)
{
    public ISet<Class> Domains => this.Objects(Vocabulary.RdfsDomain, NodeMappings.From, Class.Wrap);

    public ISet<Resource> Ranges => this.Objects(Vocabulary.RdfsRange, NodeMappings.From, Resource.Wrap);

    internal static new Property? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Property(node)
    };
}
