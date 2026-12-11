// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests.Ontology;

public partial class ResourceNode : GraphWrapperNode
{
    protected ResourceNode(INode node, IGraph graph) : base(node, graph) { }

    public ISet<GraphWrapperNode> Types => this.Objects<GraphWrapperNode>(Vocabulary.RdfType, NodeMappings.From, ValueMappings.AsIs);

    public ISet<ResourceNode> IsDefinedBy => this.Objects(Vocabulary.RdfsIsDefinedBy, NodeMappings.From, Wrap);

    public ISet<GraphWrapperNode> Labels => this.Objects<GraphWrapperNode>(Vocabulary.RdfsLabel, NodeMappings.From, ValueMappings.AsIs);

    public ISet<GraphWrapperNode> Comments => this.Objects<GraphWrapperNode>(Vocabulary.RdfsComment, NodeMappings.From, ValueMappings.AsIs);

    internal static ResourceNode Wrap(INode node, IGraph graph) => node switch
    {
        ResourceNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ResourceNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
