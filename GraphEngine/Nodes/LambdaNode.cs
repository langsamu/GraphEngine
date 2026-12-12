// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LambdaNode
{
    public override Linq.Expression LinqExpression => LinqLambda;

    public Linq.LambdaExpression LinqLambda =>
        Linq.Expression.Lambda(
            Body.LinqExpression,
            from param in Parameters select param.LinqParameter);
}
