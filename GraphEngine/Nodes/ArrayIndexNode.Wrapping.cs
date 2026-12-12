// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArrayIndexNode : ExpressionNode
{
    protected ArrayIndexNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Array
    {
        get => this.Singular(ArrayIndexArray, Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayIndexArray, value);
    }

    public ExpressionNode? Index
    {
        get => this.Singular(ArrayIndexIndex, Choose, throwWhenMore: true);

        set => this.OverwriteNullable(ArrayIndexIndex, value);
    }

    public IList<ExpressionNode> Indexes => this.List(ArrayIndexIndexes, NodeMappings.From, Choose)!;

    public static new ArrayIndexNode Wrap(INode node, IGraph graph) => node switch
    {
        ArrayIndexNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
