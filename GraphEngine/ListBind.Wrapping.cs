// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ListBind(GraphWrapperNode node) : BaseBind(node, Vocabulary.ListBind)
{
    public IList<ElementInit> Initializers => this.List(ListBindInitializers, NodeMappings.From, ElementInit.Parse)!;
}
