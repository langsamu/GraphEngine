// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class Node(GraphWrapperNode node) : GraphWrapperNode(node, node?.Graph ?? throw new ArgumentNullException(nameof(node)))
{
    public INode? RdfType
    {
        get => this.Singular(Vocabulary.RdfType, ValueMappings.AsIs);

        set => this.OverwriteNullable(Vocabulary.RdfType, value);
    }
}
