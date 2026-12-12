// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

// TODO: Add overloads
public partial class MemberBindNode
{
    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.MemberBind(
        Member.ReflectionMember,
        from binding in Bindings select binding.LinqMemberBinding);
}
