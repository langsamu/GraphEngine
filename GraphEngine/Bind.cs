// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Bind
{
    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.Bind(Member.ReflectionMember, Expression.LinqExpression);
}
