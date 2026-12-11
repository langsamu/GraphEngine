// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class Binder : Typed
{
    protected Binder(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public string Name
    {
        get => this.Singular(BinderName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.OverwriteNullable(BinderName, value);
    }

    public ExpressionType? ExpressionType
    {
        get => this.Singular(BinderExpressionType, ExpressionType.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BinderExpressionType, value);
    }

    public IList<ArgumentInfo> Arguments => this.List(BinderArguments, NodeMappings.From, ArgumentInfo.Wrap)!;

    internal static Binder? Choose(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return null;
        }

        return node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
        {
            INode t when t.Equals(Vocabulary.InvokeMember) => InvokeMember.Wrap(node, node.Graph),
            INode t when t.Equals(Vocabulary.BinaryOperation) => BinaryOperation.Wrap(node, node.Graph),

            null => throw new GraphEngineException($"type not found on node {node}"),
            var t => throw new GraphEngineException($"unknown binder type {t} on node {node}"),
        };
    }
}
