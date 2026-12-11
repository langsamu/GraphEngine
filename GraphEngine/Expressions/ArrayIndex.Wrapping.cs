// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ArrayIndex : Expression
{
    protected ArrayIndex(INode node, IGraph graph) : base(node, graph) { }

    public Expression Array
    {
        get => this.Singular(ArrayIndexArray, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ArrayIndexArray, value);
    }

    public Expression? Index
    {
        get => this.Singular(ArrayIndexIndex, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(ArrayIndexIndex, value);
    }

    public IList<Expression> Indexes => this.List(ArrayIndexIndexes, NodeMappings.From, Expression.Choose)!;

    public static ArrayIndex Wrap(INode node, IGraph graph) => node switch
    {
        ArrayIndex { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
