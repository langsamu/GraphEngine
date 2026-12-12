// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class DynamicNode : ExpressionNode
{
    protected DynamicNode(INode node, IGraph graph) : base(node, graph) { }

    public BinderNode Binder
    {
        get => this.Singular(DynamicBinder, BinderNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicBinder, value);
    }

    public TypeNode ReturnType
    {
        get => this.Singular(DynamicReturnType, TypeNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicReturnType, value);
    }

    public IList<ExpressionNode> Arguments => this.List(DynamicArguments, NodeMappings.From, ExpressionNode.Choose)!;

    public static DynamicNode Wrap(INode node, IGraph graph) => node switch
    {
        DynamicNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
