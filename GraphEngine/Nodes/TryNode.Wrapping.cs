// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TryNode : ExpressionNode
{
    protected TryNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode? Type
    {
        get => this.Singular(TryType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(TryType, value);
    }

    public ExpressionNode Body
    {
        get => this.Singular(TryBody, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TryBody, value);
    }

    public ExpressionNode? Finally
    {
        get => this.Singular(TryFinally, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(TryFinally, value);
    }

    public ExpressionNode? Fault
    {
        get => this.Singular(TryFault, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(TryFault, value);
    }

    public IList<CatchNode> Handlers => this.List(TryHandlers, NodeMappings.From, CatchNode.Wrap)!;

    public static TryNode Wrap(INode node, IGraph graph) => node switch
    {
        TryNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
