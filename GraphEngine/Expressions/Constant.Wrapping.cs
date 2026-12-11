// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Constant : Expression
{
    protected Constant(INode node, IGraph graph) : base(node, graph) { }

    public object? Value
    {
        get => this.Singular(ConstantValue, LocalValueMappings.AsObject, throwWhenMore: true);

        set => this.OverwriteNullable(ConstantValue, value, (v, g) => v.AsNode(g).In(g));
    }

    public Type? Type
    {
        get => this.Singular(ConstantType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(ConstantType, value);
    }

    public static Constant Wrap(INode node, IGraph graph) => node switch
    {
        Constant { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
