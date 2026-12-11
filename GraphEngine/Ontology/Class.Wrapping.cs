// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public partial class Class : Resource
{
    protected Class(INode node, IGraph graph) : base(node, graph) { }

    public ISet<Class> SubClassOf => this.Objects(Vocabulary.SubClassOf, NodeMappings.From, Wrap);

    internal static new Class Wrap(INode node, IGraph graph) => node switch
    {
        Class { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static new Class? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
