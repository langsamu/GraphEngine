// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Parameter : Expression
{
    protected Parameter(INode node, IGraph graph) : base(node, graph) { }

    public Type Type
    {
        get => this.Singular(ParameterType, Type.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ParameterType, value);
    }

    public string? Name
    {
        get => this.Singular(ParameterName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(ParameterName, value);
    }

    public static Parameter Wrap(INode node, IGraph graph) => node switch
    {
        Parameter { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Parameter? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
