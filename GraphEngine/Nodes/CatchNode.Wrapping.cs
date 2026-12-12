// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CatchNode : GraphWrapperNode
{
    protected CatchNode(INode node, IGraph graph) : base(node, graph) { }

    public TypeNode? Type
    {
        get => this.Singular(CatchType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CatchType, value);
    }

    public ExpressionNode Body
    {
        get => this.Singular(CatchBody, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CatchBody, value);
    }

    public ParameterNode? Variable
    {
        get => this.Singular(CatchVariable, ParameterNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CatchVariable, value);
    }

    public ExpressionNode? Filter
    {
        get => this.Singular(CatchFilter, ExpressionNode.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(CatchFilter, value);
    }

    internal static CatchNode Wrap(INode node, IGraph graph) => node switch
    {
        CatchNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static CatchNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
