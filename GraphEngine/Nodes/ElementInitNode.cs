// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ElementInitNode
{
    public Linq.ElementInit LinqElementInit => this switch
    {
        ElementInitNode { AddMethod.ReflectionMethod: { } addMethod } => Linq.Expression.ElementInit(
            addMethod,
            Arguments.LinqExpressions()),

        _ => throw new InvalidOperationException($"{nameof(AddMethod)} of {this} not found.")
    };
}
