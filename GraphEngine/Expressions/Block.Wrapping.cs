// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Block : Expression
{
    protected Block(INode node, IGraph graph) : base(node, graph) { }

    public Type? Type
    {
        get => this.Singular(BlockType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(BlockType, value);
    }

    public IList<Expression> Expressions => this.List(BlockExpressions, NodeMappings.From, Expression.Choose)!;

    public IList<Parameter> Variables => this.List(BlockVariables, NodeMappings.From, Parameter.Wrap)!;

    public static Block Wrap(INode node, IGraph graph) => node switch
    {
        Block { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
