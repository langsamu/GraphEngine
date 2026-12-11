// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Lambda(GraphWrapperNode node) : Expression(node)
{
    public Expression Body
    {
        get => this.Singular(LambdaBody, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LambdaBody, value);
    }

    public IList<Parameter> Parameters => this.List(LambdaParameters, NodeMappings.From, Parameter.Parse)!;

    internal static new Lambda? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Lambda(node)
    };
}
