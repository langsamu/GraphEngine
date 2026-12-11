// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract class Binder(NodeWithGraph node, INode type) : Node(node, type)
{
    public string Name
    {
        get => this.Singular(BinderName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.OverwriteNullable(BinderName, value);
    }

    public ExpressionType? ExpressionType
    {
        get => this.Singular(BinderExpressionType, Mapping(ExpressionType.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(BinderExpressionType, value);
    }

    public IList<ArgumentInfo> Arguments => this.List(BinderArguments, Identity, Mapping(ArgumentInfo.Parse))!;

    internal abstract CallSiteBinder SystemBinder { get; }

    internal static Binder Parse(NodeWithGraph node)
    {
        ArgumentNullException.ThrowIfNull(node);

        return node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
        {
            INode t when t.Equals(Vocabulary.InvokeMember) => new InvokeMember(node),
            INode t when t.Equals(Vocabulary.BinaryOperation) => new BinaryOperation(node),

            null => throw new GraphEngineException($"type not found on node {node}"),
            var t => throw new GraphEngineException($"unknown binder type {t} on node {node}"),
        };
    }
}
