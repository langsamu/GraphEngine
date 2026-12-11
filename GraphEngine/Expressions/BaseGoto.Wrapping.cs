// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class BaseGoto(GraphWrapperNode node, INode type) : Expression(node, type)
{
    public Target Target
    {
        get => this.Singular(GotoTarget, Target.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(GotoTarget, value);
    }

    public Type? Type
    {
        get => this.Singular(GotoType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(GotoType, value);
    }

    public Expression? Value
    {
        get => this.Singular(GotoValue, Expression.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(GotoValue, value);
    }
}
