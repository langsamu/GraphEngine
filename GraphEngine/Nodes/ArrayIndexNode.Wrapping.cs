// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArrayIndexNode : ExpressionNode
{
    protected ArrayIndexNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Array
    {
        get => this.Singular(ArrayIndexArray, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayIndexArray, value);
    }

    public ExpressionNode? Index
    {
        get => this.Singular(ArrayIndexIndex, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(ArrayIndexIndex, value);
    }

    public IList<ExpressionNode> Indexes => this.List(ArrayIndexIndexes, NodeMappings.From, ExpressionNode.Choose)!;

    public static ArrayIndexNode Wrap(INode node, IGraph graph) => node switch
    {
        ArrayIndexNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
