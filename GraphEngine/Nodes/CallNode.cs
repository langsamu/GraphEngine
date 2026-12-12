// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CallNode
{
    public override Linq.Expression LinqExpression => this switch
    {
        CallNode { Instance: null, Method.ReflectionMethod: { } method } => Linq.Expression.Call(
            method,
            Arguments.LinqExpressions()),

        CallNode { Instance.LinqExpression: { } instance, Method.ReflectionMethod: { } method } => Linq.Expression.Call(
            instance,
            method,
            Arguments.LinqExpressions()),

        CallNode { Type.SystemType: { } type, MethodName: { } name } => Linq.Expression.Call(
            type,
            name,
            [.. (from typeArg in TypeArguments select typeArg.SystemType)],
            [.. Arguments.LinqExpressions()]),

        CallNode { Instance.LinqExpression: { } instance, MethodName: { } name } => Linq.Expression.Call(
            instance,
            name,
            [.. (from typeArg in TypeArguments select typeArg.SystemType)],
            [.. Arguments.LinqExpressions()]),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Method)}, or a {nameof(MethodName)} with a {nameof(Type)} or an {nameof(Instance)}.")
    };
}
