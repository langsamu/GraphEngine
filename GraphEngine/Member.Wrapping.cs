// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Member : GraphWrapperNode
{
    protected Member(INode node, IGraph graph) : base(node, graph) { }

    public Type Type
    {
        get => this.Singular(MemberType, Type.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberType, value);
    }

    public string Name
    {
        get => this.Singular(MemberName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberName, value);
    }

    internal static Member Wrap(INode node, IGraph graph) => node switch
    {
        Member { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Member? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
