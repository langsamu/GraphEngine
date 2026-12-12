// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class IfThenElseNode : ConditionNode
{
    protected IfThenElseNode(INode node, IGraph graph) : base(node, graph, Vocabulary.IfThenElse) { }

    public static new IfThenElseNode Wrap(INode node, IGraph graph) => node switch
    {
        IfThenElseNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
