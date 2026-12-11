// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class BaseGoto
{
    public override Linq.Expression LinqExpression => Linq.Expression.MakeGoto(Kind, Target.LinqTarget, Value?.LinqExpression, Type?.SystemType ?? typeof(void));

    protected abstract Linq.GotoExpressionKind Kind { get; }

    public static BaseGoto Create(GraphWrapperNode node, Linq.GotoExpressionKind kind)
    {
        ArgumentNullException.ThrowIfNull(node);

        return kind switch
        {
            Linq.GotoExpressionKind.Goto => Goto.Wrap(node, node.Graph),
            Linq.GotoExpressionKind.Return => Return.Wrap(node, node.Graph),
            Linq.GotoExpressionKind.Break => Break.Wrap(node, node.Graph),
            Linq.GotoExpressionKind.Continue => Continue.Wrap(node, node.Graph),

            _ => throw new GraphEngineException("{type} is not goto")
        };
    }
}
