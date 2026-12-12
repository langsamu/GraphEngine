// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CallNode
{
    public override Expression LinqExpression => this switch
    {
        CallNode { Instance: null, Method.ReflectionMethod: { } method } => Expression.Call(
            method,
            Arguments.LinqExpressions()),

        CallNode { Instance.LinqExpression: { } instance, Method.ReflectionMethod: { } method } => Expression.Call(
            instance,
            method,
            Arguments.LinqExpressions()),

        CallNode { Type.SystemType: { } type, MethodName: { } name } => Expression.Call(
            type,
            name,
            [.. (from typeArg in TypeArguments select typeArg.SystemType)],
            [.. Arguments.LinqExpressions()]),

        CallNode { Instance.LinqExpression: { } instance, MethodName: { } name } => Expression.Call(
            instance,
            name,
            [.. (from typeArg in TypeArguments select typeArg.SystemType)],
            [.. Arguments.LinqExpressions()]),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Method)}, or a {nameof(MethodName)} with a {nameof(Type)} or an {nameof(Instance)}.")
    };
}
