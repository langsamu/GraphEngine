// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public class Resource(GraphWrapperNode node) : GraphWrapperNode(node, node.Graph)
{
    public Uri? Uri => NodeType == NodeType.Uri ? ((IUriNode)this).Uri : null;

    public ISet<GraphWrapperNode> Types => this.Objects<GraphWrapperNode>(Vocabulary.RdfType, NodeMappings.From, ValueMappings.AsIs);

    public ISet<Resource> IsDefinedBy => this.Objects(Vocabulary.RdfsIsDefinedBy, NodeMappings.From, Wrap);

    public ISet<GraphWrapperNode> Labels => this.Objects<GraphWrapperNode>(Vocabulary.RdfsLabel, NodeMappings.From, ValueMappings.AsIs);

    public ISet<GraphWrapperNode> Comments => this.Objects<GraphWrapperNode>(Vocabulary.RdfsComment, NodeMappings.From, ValueMappings.AsIs);

    internal static Resource? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Resource(node)
    };
}
