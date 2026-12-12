// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LambdaNode
{
    public override Expression LinqExpression => LinqLambda;

    public LambdaExpression LinqLambda =>
        Expression.Lambda(
            Body.LinqExpression,
            from param in Parameters select param.LinqParameter);
}
