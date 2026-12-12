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

    public ExpressionTypeNode? ExpressionType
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

        return node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
        {
            INode t when t.Equals(Vocabulary.InvokeMember) => InvokeMemberNode.Wrap(node, node.Graph),
            INode t when t.Equals(Vocabulary.BinaryOperation) => BinaryOperationNode.Wrap(node, node.Graph),

            null => throw new GraphEngineException($"type not found on node {node}"),
            var t => throw new GraphEngineException($"unknown binder type {t} on node {node}"),
        };
    }
}
