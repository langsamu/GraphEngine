// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class MemberBind(GraphWrapperNode node) : BaseBind(node, Vocabulary.MemberBind)
{
    public IList<BaseBind> Bindings => this.List(MemberBindBindings, NodeMappings.From, BaseBind.Parse)!;
}
