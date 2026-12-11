// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class ElementInit(NodeWithGraph node) : Node(node)
{
    public Method AddMethod
    {
        get => this.Singular(ElementInitAddMethod, Mapping(Method.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ElementInitAddMethod, value);
    }

    public IList<Expression> Arguments => this.List(ElementInitArguments, Identity, Mapping(Expression.Parse))!;

    public Linq.ElementInit LinqElementInit => this switch
    {
        ElementInit { AddMethod.ReflectionMethod: { } addMethod } => Linq.Expression.ElementInit(
            addMethod,
            Arguments.LinqExpressions()),

        _ => throw new InvalidOperationException($"{nameof(AddMethod)} of {this} not found.")
    };

    internal static ElementInit Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new ElementInit(node)
    };
}
