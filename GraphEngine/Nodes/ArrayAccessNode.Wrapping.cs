// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArrayAccessNode : ExpressionNode
{
    protected ArrayAccessNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Array
    {
        get => this.Singular(ArrayAccessArray, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayAccessArray, value);
    }

    public IList<ExpressionNode> Indexes => this.List(ArrayAccessIndexes, NodeMappings.From, ExpressionNode.Choose)!;

    public static ArrayAccessNode Wrap(INode node, IGraph graph) => node switch
    {
        ArrayAccessNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
