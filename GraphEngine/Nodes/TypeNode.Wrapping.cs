// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypeNode : GraphWrapperNode
{
    protected TypeNode(INode node, IGraph graph) : base(node, graph) { }

    public string Name
    {
        get => this.Singular(TypeName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TypeName, value);
    }

    public IList<TypeNode> Arguments => this.List(TypeArguments, NodeMappings.From, Wrap)!;

    public static TypeNode Wrap(INode node, IGraph graph) => node switch
    {
        TypeNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static TypeNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
