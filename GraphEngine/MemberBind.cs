// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Add overloads
public class MemberBind(GraphWrapperNode node) : BaseBind(node, Vocabulary.MemberBind)
{
    public IList<BaseBind> Bindings => this.List(MemberBindBindings, NodeMappings.From, BaseBind.Parse)!;

    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.MemberBind(
        Member.ReflectionMember,
        from binding in Bindings select binding.LinqMemberBinding);
}
