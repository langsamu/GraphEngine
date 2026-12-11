// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Property : MemberAccess
{
    protected Property(INode node, IGraph graph) : base(node, graph, Vocabulary.Property) { }

    public IList<Expression> Arguments => this.List(PropertyArguments, NodeMappings.From, Expression.Choose)!;

    public static Property Wrap(INode node, IGraph graph) => node switch
    {
        Property { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
