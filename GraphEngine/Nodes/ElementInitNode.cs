// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ElementInitNode
{
    public ElementInit LinqElementInit => this switch
    {
        ElementInitNode { AddMethod.ReflectionMethod: { } addMethod } => Expression.ElementInit(
            addMethod,
            Arguments.LinqExpressions()),

        _ => throw new InvalidOperationException($"{nameof(AddMethod)} of {this} not found.")
    };
}
