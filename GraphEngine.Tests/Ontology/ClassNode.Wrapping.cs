// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests.Ontology;

public partial class ClassNode : ResourceNode
{
    protected ClassNode(INode node, IGraph graph) : base(node, graph) { }

    public ISet<ClassNode> SubClassOf => this.Objects(Vocabulary.SubClassOf, NodeMappings.From, Wrap);

    internal static new ClassNode Wrap(INode node, IGraph graph) => node switch
    {
        ClassNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static new ClassNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
