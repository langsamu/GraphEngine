// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class BaseBindNode
{
    public abstract Linq.MemberBinding LinqMemberBinding { get; }

    public static BaseBindNode Create(GraphWrapperNode node, Linq.MemberBindingType kind)
    {
        ArgumentNullException.ThrowIfNull(node);

        return kind switch
        {
            Linq.MemberBindingType.Assignment => BindNode.Wrap(node, node.Graph),
            Linq.MemberBindingType.MemberBinding => MemberBindNode.Wrap(node, node.Graph),
            Linq.MemberBindingType.ListBinding => ListBindNode.Wrap(node, node.Graph),

            _ => throw new GraphEngineException("{type} is not memberbind")
        };
    }
}
