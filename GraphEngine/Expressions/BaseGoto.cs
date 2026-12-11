// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract class BaseGoto(GraphWrapperNode node, INode type) : Expression(node, type)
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

    public override Linq.Expression LinqExpression => Linq.Expression.MakeGoto(Kind, Target.LinqTarget, Value?.LinqExpression, Type?.SystemType ?? typeof(void));

    protected abstract Linq.GotoExpressionKind Kind { get; }

    public static BaseGoto Create(GraphWrapperNode node, Linq.GotoExpressionKind kind) => kind switch
    {
        Linq.GotoExpressionKind.Goto => new Goto(node),
        Linq.GotoExpressionKind.Return => new Return(node),
        Linq.GotoExpressionKind.Break => new Break(node),
        Linq.GotoExpressionKind.Continue => new Continue(node),

        _ => throw new GraphEngineException("{type} is not goto")
    };
}
