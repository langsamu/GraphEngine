// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class BaseBind
{
    public abstract Linq.MemberBinding LinqMemberBinding { get; }

    public static BaseBind Create(GraphWrapperNode node, Linq.MemberBindingType kind)
    {
        ArgumentNullException.ThrowIfNull(node);

        return kind switch
        {
            Linq.MemberBindingType.Assignment => Bind.Wrap(node, node.Graph),
            Linq.MemberBindingType.MemberBinding => MemberBind.Wrap(node, node.Graph),
            Linq.MemberBindingType.ListBinding => ListBind.Wrap(node, node.Graph),

            _ => throw new GraphEngineException("{type} is not memberbind")
        };
    }
}
