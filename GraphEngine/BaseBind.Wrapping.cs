// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class BaseBind : Typed
{
    protected BaseBind(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public Member Member
    {
        get => this.Singular(BindMember, Member.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BindMember, value);
    }

    internal static BaseBind? Choose(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return null;
        }

        return node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
        {
            INode t when t.Equals(Vocabulary.Bind) => Bind.Wrap(node, node.Graph),
            INode t when t.Equals(Vocabulary.ListBind) => ListBind.Wrap(node, node.Graph),
            INode t when t.Equals(Vocabulary.MemberBind) => MemberBind.Wrap(node, node.Graph),

            null => throw new GraphEngineException($"type not found on node {node}"),
            var t => throw new GraphEngineException($"unknown bind type {t} on node {node}"),
        };
    }
}
