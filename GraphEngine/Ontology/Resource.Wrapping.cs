// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public partial class Resource : GraphWrapperNode
{
    protected Resource(INode node, IGraph graph) : base(node, graph) { }

    public ISet<GraphWrapperNode> Types => this.Objects<GraphWrapperNode>(Vocabulary.RdfType, NodeMappings.From, ValueMappings.AsIs);

    public ISet<Resource> IsDefinedBy => this.Objects(Vocabulary.RdfsIsDefinedBy, NodeMappings.From, Wrap);

    public ISet<GraphWrapperNode> Labels => this.Objects<GraphWrapperNode>(Vocabulary.RdfsLabel, NodeMappings.From, ValueMappings.AsIs);

    public ISet<GraphWrapperNode> Comments => this.Objects<GraphWrapperNode>(Vocabulary.RdfsComment, NodeMappings.From, ValueMappings.AsIs);

    internal static Resource Wrap(INode node, IGraph graph) => node switch
    {
        Resource { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Resource? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
