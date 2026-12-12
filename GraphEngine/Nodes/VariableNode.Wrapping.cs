// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public class VariableNode : ParameterNode
{
    protected VariableNode(INode node, IGraph graph) : base(node, graph) { }

    public static new VariableNode Wrap(INode node, IGraph graph) => node switch
    {
        VariableNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
