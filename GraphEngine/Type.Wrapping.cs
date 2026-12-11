// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Type : GraphWrapperNode
{
    protected Type(INode node, IGraph graph) : base(node, graph) { }

    public string Name
    {
        get => this.Singular(TypeName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeName, value);
    }

    public IList<Type> Arguments => this.List(TypeArguments, NodeMappings.From, Wrap)!;

    public static Type Wrap(INode node, IGraph graph) => node switch
    {
        Type { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Type? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
