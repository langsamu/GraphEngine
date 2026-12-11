// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Case : GraphWrapperNode
{
    protected Case(INode node, IGraph graph) : base(node, graph) { }

    public Expression Body
    {
        get => this.Singular(CaseBody, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CaseBody, value);
    }

    public IList<Expression> TestValues => this.List(CaseTestValues, NodeMappings.From, Expression.Choose)!;

    internal static Case Wrap(INode node, IGraph graph) => node switch
    {
        Case { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Case? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
