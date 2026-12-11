// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Bind(GraphWrapperNode node) : BaseBind(node, Vocabulary.Bind)
{
    public Expression Expression
    {
        get => this.Singular(BindExpression, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BindExpression, value);
    }

    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.Bind(Member.ReflectionMember, Expression.LinqExpression);
}
