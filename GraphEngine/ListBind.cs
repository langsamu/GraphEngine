// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class ListBind(GraphWrapperNode node) : BaseBind(node, Vocabulary.ListBind)
{
    public IList<ElementInit> Initializers => this.List(ListBindInitializers, NodeMappings.From, ElementInit.Parse)!;

    public override Linq.MemberBinding LinqMemberBinding => Linq.Expression.ListBind(
        Member.ReflectionMember,
        from initializer in Initializers select initializer.LinqElementInit);
}
