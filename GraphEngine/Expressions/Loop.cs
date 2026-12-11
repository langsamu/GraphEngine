// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

internal sealed class Loop(NodeWithGraph node) : Expression(node)
{
    public Expression Body
    {
        get => this.Singular(LoopBody, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LoopBody, value);
    }

    public Target? Break
    {
        get => this.Singular(LoopBreak, Mapping(Target.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(LoopBreak, value);
    }

    public Target? Continue
    {
        get => this.Singular(LoopContinue, Mapping(Target.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(LoopContinue, value);
    }

    public override Linq.Expression LinqExpression => this switch
    {
        { Break: not null, Continue: not null } => Linq.Expression.Loop(Body.LinqExpression, Break.LinqTarget, Continue.LinqTarget),
        { Break: not null } => Linq.Expression.Loop(Body.LinqExpression, Break.LinqTarget),
        _ => Linq.Expression.Loop(Body.LinqExpression)
    };
}
