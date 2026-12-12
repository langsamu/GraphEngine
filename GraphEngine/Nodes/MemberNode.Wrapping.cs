// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class MemberNode : GraphWrapperNode
{
    protected MemberNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode Type
    {
        get => this.Singular(MemberType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberType, value);
    }

    public string Name
    {
        get => this.Singular(MemberName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberName, value);
    }

    internal static MemberNode Wrap(INode node, IGraph graph) => node switch
    {
        MemberNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static MemberNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
