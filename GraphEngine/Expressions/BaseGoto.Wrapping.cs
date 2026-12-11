// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class BaseGoto : Expression
{
    protected BaseGoto(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public Target Target
    {
        get => this.Singular(GotoTarget, Target.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(GotoTarget, value);
    }

    public Type? Type
    {
        get => this.Singular(GotoType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(GotoType, value);
    }

    public Expression? Value
    {
        get => this.Singular(GotoValue, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(GotoValue, value);
    }
}
