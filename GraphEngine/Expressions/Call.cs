// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Call(NodeWithGraph node) : Expression(node)
{
    public Expression? Instance
    {
        get => GetOptional(CallInstance, Parse);

        set => SetOptional(CallInstance, value);
    }

    public Type? Type
    {
        get => GetOptional(CallType, Type.Parse);

        set => SetOptional(CallType, value);
    }

    public Method? Method
    {
        get => GetOptional(CallMethod, Method.Parse);

        set => SetOptional(CallMethod, value);
    }

    public string? MethodName
    {
        get => GetOptional(CallMethodName, AsString);

        set => SetOptional(CallMethodName, value);
    }

    public ICollection<Expression> Arguments => Collection(CallArguments, Parse);

    public ICollection<Type> TypeArguments => Collection(CallTypeArguments, Type.Parse);

    public override Linq.Expression LinqExpression => this switch
    {
        Call { Instance: null, Method.ReflectionMethod: { } method } => Linq.Expression.Call(
            method,
            Arguments.LinqExpressions()),

        Call { Instance.LinqExpression: { } instance, Method.ReflectionMethod: { } method } => Linq.Expression.Call(
            instance,
            method,
            Arguments.LinqExpressions()),

        Call { Type.SystemType: { } type, MethodName: { } name } => Linq.Expression.Call(
            type,
            name,
            [.. (from typeArg in TypeArguments select typeArg.SystemType)],
            [.. Arguments.LinqExpressions()]),

        Call { Instance.LinqExpression: { } instance, MethodName: { } name } => Linq.Expression.Call(
            instance,
            name,
            [.. (from typeArg in TypeArguments select typeArg.SystemType)],
            [.. Arguments.LinqExpressions()]),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Method)}, or a {nameof(MethodName)} with a {nameof(Type)} or an {nameof(Instance)}.")
    };
}
