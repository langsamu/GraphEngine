// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

internal sealed partial class Loop
{
    public override Linq.Expression LinqExpression => this switch
    {
        { Break: not null, Continue: not null } => Linq.Expression.Loop(Body.LinqExpression, Break.LinqTarget, Continue.LinqTarget),
        { Break: not null } => Linq.Expression.Loop(Body.LinqExpression, Break.LinqTarget),
        _ => Linq.Expression.Loop(Body.LinqExpression)
    };
}
