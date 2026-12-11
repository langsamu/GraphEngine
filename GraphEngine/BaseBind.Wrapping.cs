// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class BaseBind(GraphWrapperNode node, INode type) : Node(node, type)
{
    public Member Member
    {
        get => this.Singular(BindMember, Member.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BindMember, value);
    }

    internal static BaseBind? Parse(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return null;
        }

        return node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
        {
            INode t when t.Equals(Vocabulary.Bind) => new Bind(node),
            INode t when t.Equals(Vocabulary.ListBind) => new ListBind(node),
            INode t when t.Equals(Vocabulary.MemberBind) => new MemberBind(node),

            null => throw new GraphEngineException($"type not found on node {node}"),
            var t => throw new GraphEngineException($"unknown bind type {t} on node {node}"),
        };
    }
}
