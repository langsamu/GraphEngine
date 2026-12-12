// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class MemberInitNode
{
    public override Expression LinqExpression => Expression.MemberInit(
        NewExpression.LinqNewExpression,
        from binding in Bindings select binding.LinqMemberBinding);
}
