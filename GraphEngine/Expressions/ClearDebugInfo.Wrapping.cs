// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ClearDebugInfo : DebugInfo
{
    protected ClearDebugInfo(INode node, IGraph graph) : base(node, graph, Vocabulary.ClearDebugInfo) { }

    public static new ClearDebugInfo Wrap(INode node, IGraph graph) => node switch
    {
        ClearDebugInfo { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
