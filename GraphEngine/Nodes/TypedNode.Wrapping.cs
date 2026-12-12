// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypedNode : GraphWrapperNode
{
    protected TypedNode(INode node, IGraph graph) : base(node, graph) { }

    public INode? RdfType
    {
        get => this.Singular(Vocabulary.RdfType, ValueMappings.AsIs);

        set => this.OverwriteNullable(Vocabulary.RdfType, value);
    }
}
