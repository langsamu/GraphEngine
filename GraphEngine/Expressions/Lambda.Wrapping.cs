// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Lambda : Expression
{
    protected Lambda(INode node, IGraph graph) : base(node, graph) { }

    public Expression Body
    {
        get => this.Singular(LambdaBody, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LambdaBody, value);
    }

    public IList<Parameter> Parameters => this.List(LambdaParameters, NodeMappings.From, Parameter.Wrap)!;

    internal static Lambda Wrap(INode node, IGraph graph) => node switch
    {
        Lambda { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Lambda? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
