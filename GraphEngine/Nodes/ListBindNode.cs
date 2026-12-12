// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ListBindNode
{
    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.ListBind(
        Member.ReflectionMember,
        from initializer in Initializers select initializer.LinqElementInit);
}
