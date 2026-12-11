// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Method : Member
{
    protected Method(INode node, IGraph graph) : base(node, graph) { }

    public IList<Type> TypeArguments => this.List(MethodTypeArguments, NodeMappings.From, Type.Wrap)!;

    internal static new Method Wrap(INode node, IGraph graph) => node switch
    {
        Method { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static new Method? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
