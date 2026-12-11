// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Block(GraphWrapperNode node) : Expression(node)
{
    public Type? Type
    {
        get => this.Singular(BlockType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(BlockType, value);
    }

    public IList<Expression> Expressions => this.List(BlockExpressions, NodeMappings.From, Expression.Parse)!;

    public IList<Parameter> Variables => this.List(BlockVariables, NodeMappings.From, Parameter.Parse)!;
}
