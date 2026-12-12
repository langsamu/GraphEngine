// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class ExpressionNode
{
    public abstract Linq.Expression LinqExpression { get; }
}
