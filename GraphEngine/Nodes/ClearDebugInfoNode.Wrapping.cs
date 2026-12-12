// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ClearDebugInfoNode : DebugInfoNode
{
    protected ClearDebugInfoNode(INode node, IGraph graph) : base(node, graph, Vocabulary.ClearDebugInfo) { }

    public static new ClearDebugInfoNode Wrap(INode node, IGraph graph) => node switch
    {
        ClearDebugInfoNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
