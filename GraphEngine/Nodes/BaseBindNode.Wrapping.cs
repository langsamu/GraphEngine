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

        return Wrap(node, node.Graph).RdfType switch
        {
            var t when t.Contains(Bind) => BindNode.Wrap(node, node.Graph),
            var t when t.Contains(ListBind) => ListBindNode.Wrap(node, node.Graph),
            var t when t.Contains(MemberBind) => MemberBindNode.Wrap(node, node.Graph),

            { Count: 0 } => throw new GraphEngineException($"type not found on node {node}"),
            var unknown => throw new GraphEngineException($"Unknown bind type {string.Join(", ", unknown)} on node {node}"),
        };
    }
}
