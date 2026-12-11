// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ListBind
{
    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.ListBind(
        Member.ReflectionMember,
        from initializer in Initializers select initializer.LinqElementInit);
}
