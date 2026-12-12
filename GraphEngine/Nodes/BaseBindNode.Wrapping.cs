// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class BaseBindNode : TypedNode
{
    protected BaseBindNode(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public MemberNode Member
    {
        get => this.Singular(BindMember, MemberNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BindMember, value);
    }

    internal static BaseBindNode? Choose(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return null;
        }

        return node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
        {
            INode t when t.Equals(Vocabulary.Bind) => BindNode.Wrap(node, node.Graph),
            INode t when t.Equals(Vocabulary.ListBind) => ListBindNode.Wrap(node, node.Graph),
            INode t when t.Equals(Vocabulary.MemberBind) => MemberBindNode.Wrap(node, node.Graph),

            null => throw new GraphEngineException($"type not found on node {node}"),
            var t => throw new GraphEngineException($"unknown bind type {t} on node {node}"),
        };
    }
}
