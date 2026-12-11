// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Call(NodeWithGraph node) : Expression(node)
{
    public Expression? Instance
    {
        get => this.Singular(CallInstance, Mapping(Parse), throwWhenMore: true);

        set => this.OverwriteNullable(CallInstance, value);
    }

    public Type? Type
    {
        get => this.Singular(CallType, Mapping(Type.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(CallType, value);
    }

    public Method? Method
    {
        get => this.Singular(CallMethod, Mapping(Method.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(CallMethod, value);
    }

    public string? MethodName
    {
        get => this.Singular(CallMethodName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(CallMethodName, value);
    }

    public IList<Expression> Arguments => this.List(CallArguments, Identity, Mapping(Parse))!;

    public IList<Type> TypeArguments => this.List(CallTypeArguments, Identity, Mapping(Type.Parse))!;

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
