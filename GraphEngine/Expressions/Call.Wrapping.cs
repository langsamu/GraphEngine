// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Call : Expression
{
    protected Call(INode node, IGraph graph) : base(node, graph) { }

    public Expression? Instance
    {
        get => this.Singular(CallInstance, Choose, throwWhenMore: true);

        set => this.OverwriteNullable(CallInstance, value);
    }

    public Type? Type
    {
        get => this.Singular(CallType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CallType, value);
    }

    public Method? Method
    {
        get => this.Singular(CallMethod, Method.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CallMethod, value);
    }

    public string? MethodName
    {
        get => this.Singular(CallMethodName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(CallMethodName, value);
    }

    public IList<Expression> Arguments => this.List(CallArguments, NodeMappings.From, Choose)!;

    public IList<Type> TypeArguments => this.List(CallTypeArguments, NodeMappings.From, Type.Wrap)!;

    public static Call Wrap(INode node, IGraph graph) => node switch
    {
        Call { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
