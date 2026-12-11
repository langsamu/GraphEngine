// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class BaseBind
{
    public abstract Linq.MemberBinding LinqMemberBinding { get; }

    public static BaseBind Create(GraphWrapperNode node, Linq.MemberBindingType kind) => kind switch
    {
        Linq.MemberBindingType.Assignment => new Bind(node),
        Linq.MemberBindingType.MemberBinding => new MemberBind(node),
        Linq.MemberBindingType.ListBinding => new ListBind(node),

        _ => throw new GraphEngineException("{type} is not memberbind")
    };
}
