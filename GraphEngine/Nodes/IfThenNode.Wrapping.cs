// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class IfThenNode : ConditionNode
{
    protected IfThenNode(INode node, IGraph graph) : base(node, graph, Vocabulary.IfThen) { }

    public static new IfThenNode Wrap(INode node, IGraph graph) => node switch
    {
        IfThenNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
