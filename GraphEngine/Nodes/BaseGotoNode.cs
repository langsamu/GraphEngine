// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class BaseGotoNode
{
    public override Expression LinqExpression => Expression.MakeGoto(Kind, Target.LinqTarget, Value?.LinqExpression, Type?.SystemType ?? typeof(void));

    protected abstract GotoExpressionKind Kind { get; }

    public static BaseGotoNode Create(GraphWrapperNode node, GotoExpressionKind kind)
    {
        ArgumentNullException.ThrowIfNull(node);

        return kind switch
        {
            GotoExpressionKind.Goto => GotoNode.Wrap(node, node.Graph),
            GotoExpressionKind.Return => ReturnNode.Wrap(node, node.Graph),
            GotoExpressionKind.Break => BreakNode.Wrap(node, node.Graph),
            GotoExpressionKind.Continue => ContinueNode.Wrap(node, node.Graph),

            var unknown => throw new GraphEngineException($"Unknown goto expression kind {unknown}")
        };
    }
}
