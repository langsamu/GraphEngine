// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class DefaultNode : ExpressionNode
{
    protected DefaultNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode Type
    {
        get => this.Singular(DefaultType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DefaultType, value);
    }

    public static new DefaultNode Wrap(INode node, IGraph graph) => node switch
    {
        DefaultNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
