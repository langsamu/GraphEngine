// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class BaseBindNode
{
    public abstract MemberBinding LinqMemberBinding { get; }

    public static BaseBindNode Create(GraphWrapperNode node, MemberBindingType kind)
    {
        ArgumentNullException.ThrowIfNull(node);

        return kind switch
        {
            MemberBindingType.Assignment => BindNode.Wrap(node, node.Graph),
            MemberBindingType.MemberBinding => MemberBindNode.Wrap(node, node.Graph),
            MemberBindingType.ListBinding => ListBindNode.Wrap(node, node.Graph),

            var unknown => throw new GraphEngineException($"Unknown member binding type {unknown}")
        };
    }
}
