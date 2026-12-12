// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CallNode : ExpressionNode
{
    protected CallNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode? Instance
    {
        get => this.Singular(CallInstance, Choose, throwWhenMore: true);

        set => this.OverwriteNullable(CallInstance, value);
    }

    public TypeNode? Type
    {
        get => this.Singular(CallType, TypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CallType, value);
    }

    public MethodNode? Method
    {
        get => this.Singular(CallMethod, MethodNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CallMethod, value);
    }

    public string? MethodName
    {
        get => this.Singular(CallMethodName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(CallMethodName, value);
    }

    public IList<ExpressionNode> Arguments => this.List(CallArguments, NodeMappings.From, Choose)!;

    public IList<TypeNode> TypeArguments => this.List(CallTypeArguments, NodeMappings.From, TypeNode.Wrap)!;

    public static new CallNode Wrap(INode node, IGraph graph) => node switch
    {
        CallNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
