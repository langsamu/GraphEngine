// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Add overloads
public partial class MemberBind
{
    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.MemberBind(
        Member.ReflectionMember,
        from binding in Bindings select binding.LinqMemberBinding);
}
