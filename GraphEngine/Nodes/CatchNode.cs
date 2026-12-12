// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class CatchNode
{
    public CatchBlock LinqCatchBlock => this switch
    {
        CatchNode { Type.SystemType: { } type } => Expression.MakeCatchBlock(
            type,
            Variable?.LinqParameter,
            Body.LinqExpression,
            Filter?.LinqExpression),

        CatchNode { Variable.LinqParameter: { } variable } => Expression.MakeCatchBlock(
            variable.Type,
            variable,
            Body.LinqExpression,
            Filter?.LinqExpression),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Type)} or a {nameof(Variable)}.")
    };
}
