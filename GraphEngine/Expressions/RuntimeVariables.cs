// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class RuntimeVariables(GraphWrapperNode node) : Expression(node)
{
    public IList<Parameter> Variables => this.List(RuntimeVariablesVariables, NodeMappings.From, Parameter.Parse)!;

    public override Linq.Expression LinqExpression => Linq.Expression.RuntimeVariables(from e in Variables select e.LinqParameter);
}
