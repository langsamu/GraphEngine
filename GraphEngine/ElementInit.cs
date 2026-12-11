// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ElementInit
{
    public Linq.ElementInit LinqElementInit => this switch
    {
        ElementInit { AddMethod.ReflectionMethod: { } addMethod } => Linq.Expression.ElementInit(
            addMethod,
            Arguments.LinqExpressions()),

        _ => throw new InvalidOperationException($"{nameof(AddMethod)} of {this} not found.")
    };
}
