// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ArrayAccess : Expression
{
    protected ArrayAccess(INode node, IGraph graph) : base(node, graph) { }

    public Expression Array
    {
        get => this.Singular(ArrayAccessArray, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayAccessArray, value);
    }

    public IList<Expression> Indexes => this.List(ArrayAccessIndexes, NodeMappings.From, Expression.Choose)!;

    public static ArrayAccess Wrap(INode node, IGraph graph) => node switch
    {
        ArrayAccess { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
