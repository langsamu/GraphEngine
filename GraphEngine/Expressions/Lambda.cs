// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Lambda(NodeWithGraph node) : Expression(node)
{
    public Expression Body
    {
        get => this.Singular(LambdaBody, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LambdaBody, value);
    }

    public IList<Parameter> Parameters => this.List(LambdaParameters, Identity, Mapping(Parameter.Parse))!;

    public override Linq.Expression LinqExpression => LinqLambda;

    public Linq.LambdaExpression LinqLambda =>
        Linq.Expression.Lambda(
            Body.LinqExpression,
            from param in Parameters select param.LinqParameter);

    internal static new Lambda Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new Lambda(node)
    };
}
