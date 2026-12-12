// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class BinderNode : TypedNode
{
    protected BinderNode(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public string Name
    {
        get => this.Singular(BinderName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.OverwriteNullable(BinderName, value);
    }

    public ExpressionTypeNode? ExpressionTypeNode
    {
        get => this.Singular(BinderExpressionType, ExpressionTypeNode.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BinderExpressionType, value);
    }

    public IList<ArgumentInfoNode> Arguments => this.List(BinderArguments, NodeMappings.From, ArgumentInfoNode.Wrap)!;

    internal static BinderNode? Choose(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return null;
        }

        return Wrap(node, node.Graph).RdfType switch
        {
            var t when t.Contains(InvokeMember) => InvokeMemberNode.Wrap(node, node.Graph),
            var t when t.Contains(BinaryOperation) => BinaryOperationNode.Wrap(node, node.Graph),

            { Count: 0 } => throw new GraphEngineException($"type not found on node {node}"),
            var unknown => throw new GraphEngineException($"Unknown binder type {string.Join(", ", unknown)} on node {node}"),
        };
    }
}
