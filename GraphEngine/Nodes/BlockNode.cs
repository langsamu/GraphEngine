// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BlockNode
{
    public override Expression LinqExpression => (type: Type, empty: Variables.Count == 0) switch
    {
        (type: not null, _) => Expression.Block(
            Type.SystemType,
            from e in Variables select e.LinqParameter,
            Expressions.LinqExpressions()),

        (_, empty: true) => Expression.Block(
            Expressions.LinqExpressions().ToArray()),

        _ => Expression.Block(
            from e in Variables select e.LinqParameter,
            Expressions.LinqExpressions()),
    };
}
