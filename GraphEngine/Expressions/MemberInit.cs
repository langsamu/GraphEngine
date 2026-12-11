// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class MemberInit(NodeWithGraph node) : Expression(node)
{
    public New NewExpression
    {
        get => this.Singular(MemberInitNewExpression, Mapping(New.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberInitNewExpression, value);
    }

    public IList<BaseBind> Bindings => this.List(MemberInitBindings, Identity, Mapping(BaseBind.Parse))!;

    public override Linq.Expression LinqExpression => Linq.Expression.MemberInit(
        NewExpression.LinqNewExpression,
        from binding in Bindings select binding.LinqMemberBinding);
}
