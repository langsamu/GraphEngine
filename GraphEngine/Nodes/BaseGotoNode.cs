// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class BaseGotoNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.MakeGoto(Kind, Target.LinqTarget, Value?.LinqExpression, Type?.SystemType ?? typeof(void));

    protected abstract Linq.GotoExpressionKind Kind { get; }

    public static BaseGotoNode Create(GraphWrapperNode node, Linq.GotoExpressionKind kind)
    {
        ArgumentNullException.ThrowIfNull(node);

        return kind switch
        {
            Linq.GotoExpressionKind.Goto => GotoNode.Wrap(node, node.Graph),
            Linq.GotoExpressionKind.Return => ReturnNode.Wrap(node, node.Graph),
            Linq.GotoExpressionKind.Break => BreakNode.Wrap(node, node.Graph),
            Linq.GotoExpressionKind.Continue => ContinueNode.Wrap(node, node.Graph),

            _ => throw new GraphEngineException("{type} is not goto")
        };
    }
}
