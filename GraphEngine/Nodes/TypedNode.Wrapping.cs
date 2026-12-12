// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypedNode : GraphWrapperNode
{
    protected TypedNode(INode node, IGraph graph) : base(node, graph) { }

    public static TypedNode Wrap(INode node, IGraph graph) => node switch
    {
        TypedNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    public INode? RdfType
    {
        get => this.Singular(Vocabulary.RdfType, ValueMappings.AsIs);

        set => this.OverwriteNullable(Vocabulary.RdfType, value);
    }
}
