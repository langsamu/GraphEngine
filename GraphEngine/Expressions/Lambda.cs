// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Lambda(GraphWrapperNode node) : Expression(node)
{
    public Expression Body
    {
        get => this.Singular(LambdaBody, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LambdaBody, value);
    }

    public IList<Parameter> Parameters => this.List(LambdaParameters, NodeMappings.From, Parameter.Parse)!;

    public override Linq.Expression LinqExpression => LinqLambda;

    public Linq.LambdaExpression LinqLambda =>
        Linq.Expression.Lambda(
            Body.LinqExpression,
            from param in Parameters select param.LinqParameter);

    internal static new Lambda? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Lambda(node)
    };
}
