// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class RuntimeVariablesNode : ExpressionNode
{
    protected RuntimeVariablesNode(INode node, IGraph graph) : base(node, graph) { }

    public IList<ParameterNode> Variables => this.List(RuntimeVariablesVariables, NodeMappings.From, ParameterNode.Wrap)!;

    public static new RuntimeVariablesNode Wrap(INode node, IGraph graph) => node switch
    {
        RuntimeVariablesNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
