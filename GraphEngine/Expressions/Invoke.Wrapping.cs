// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Invoke : Expression
{
    protected Invoke(INode node, IGraph graph) : base(node, graph) { }

    public Expression Expression
    {
        get => this.Singular(InvokeExpression, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(InvokeExpression, value);
    }

    public IList<Expression> Arguments => this.List(InvokeArguments, NodeMappings.From, Expression.Choose)!;

    public static Invoke Wrap(INode node, IGraph graph) => node switch
    {
        Invoke { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
