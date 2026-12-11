// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class NewArray : Expression
{
    protected NewArray(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public Type Type
    {
        get => this.Singular(NewArrayType, Type.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(NewArrayType, value);
    }

    public IList<Expression> Expressions => this.List(NewArrayExpressions, NodeMappings.From, Expression.Choose)!;
}
