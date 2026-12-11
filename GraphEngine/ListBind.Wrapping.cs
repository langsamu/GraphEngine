// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ListBind : BaseBind
{
    protected ListBind(INode node, IGraph graph) : base(node, graph, Vocabulary.ListBind) { }

    public IList<ElementInit> Initializers => this.List(ListBindInitializers, NodeMappings.From, ElementInit.Wrap)!;

    public static ListBind Wrap(INode node, IGraph graph) => node switch
    {
        ListBind { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
