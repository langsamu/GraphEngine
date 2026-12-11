// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

internal sealed partial class Loop(GraphWrapperNode node) : Expression(node)
{
    public Expression Body
    {
        get => this.Singular(LoopBody, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LoopBody, value);
    }

    public Target? Break
    {
        get => this.Singular(LoopBreak, Target.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(LoopBreak, value);
    }

    public Target? Continue
    {
        get => this.Singular(LoopContinue, Target.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(LoopContinue, value);
    }
}
