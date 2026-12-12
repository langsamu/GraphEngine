// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BindNode
{
    public override MemberBinding LinqMemberBinding => Expression.Bind(Member.ReflectionMember, ExpressionNode.LinqExpression);
}
