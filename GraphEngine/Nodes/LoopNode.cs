// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LoopNode
{
    public override Expression LinqExpression => this switch
    {
        { Break: not null, Continue: not null } => Expression.Loop(Body.LinqExpression, Break.LinqTarget, Continue.LinqTarget),
        { Break: not null } => Expression.Loop(Body.LinqExpression, Break.LinqTarget),
        _ => Expression.Loop(Body.LinqExpression)
    };
}
