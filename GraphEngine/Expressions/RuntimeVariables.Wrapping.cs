// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class RuntimeVariables : Expression
{
    protected RuntimeVariables(INode node, IGraph graph) : base(node, graph) { }

    public IList<Parameter> Variables => this.List(RuntimeVariablesVariables, NodeMappings.From, Parameter.Wrap)!;

    public static RuntimeVariables Wrap(INode node, IGraph graph) => node switch
    {
        RuntimeVariables { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
