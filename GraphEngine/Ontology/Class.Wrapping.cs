// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public partial class Class(GraphWrapperNode node) : Resource(node)
{
    public ISet<Class> SubClassOf => this.Objects(Vocabulary.SubClassOf, NodeMappings.From, Wrap);

    internal static new Class? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Class(node)
    };
}
