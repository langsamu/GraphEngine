// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class RuntimeVariables(GraphWrapperNode node) : Expression(node)
{
    public IList<Parameter> Variables => this.List(RuntimeVariablesVariables, NodeMappings.From, Parameter.Parse)!;
}
