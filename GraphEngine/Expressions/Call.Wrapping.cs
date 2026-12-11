// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Call(GraphWrapperNode node) : Expression(node)
{
    public Expression? Instance
    {
        get => this.Singular(CallInstance, Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CallInstance, value);
    }

    public Type? Type
    {
        get => this.Singular(CallType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CallType, value);
    }

    public Method? Method
    {
        get => this.Singular(CallMethod, Method.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CallMethod, value);
    }

    public string? MethodName
    {
        get => this.Singular(CallMethodName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(CallMethodName, value);
    }

    public IList<Expression> Arguments => this.List(CallArguments, NodeMappings.From, Parse)!;

    public IList<Type> TypeArguments => this.List(CallTypeArguments, NodeMappings.From, Type.Parse)!;
}
