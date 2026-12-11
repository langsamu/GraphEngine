// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ElementInit : GraphWrapperNode
{
    protected ElementInit(INode node, IGraph graph) : base(node, graph) { }

    public Method AddMethod
    {
        get => this.Singular(ElementInitAddMethod, Method.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ElementInitAddMethod, value);
    }

    public IList<Expression> Arguments => this.List(ElementInitArguments, NodeMappings.From, Expression.Choose)!;

    internal static ElementInit Wrap(INode node, IGraph graph) => node switch
    {
        ElementInit { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static ElementInit? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
