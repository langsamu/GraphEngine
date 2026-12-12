// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BindNode
{
    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.Bind(Member.ReflectionMember, Expression.LinqExpression);
}
