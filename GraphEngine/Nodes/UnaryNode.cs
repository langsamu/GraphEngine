// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class UnaryNode
{
    public override Expression LinqExpression => Expression.MakeUnary(
        ExpressionTypeNode.LinqExpressionType,
        Operand.LinqExpression,
        Type?.SystemType!,
        Method?.ReflectionMethod);

    public static UnaryNode Create(GraphWrapperNode node, ExpressionType type)
    {
        ArgumentNullException.ThrowIfNull(node);

        var unary = type switch
        {
            ExpressionType.ArrayLength or
            ExpressionType.Convert or
            ExpressionType.ConvertChecked or
            ExpressionType.Decrement or
            ExpressionType.Increment or
            ExpressionType.IsFalse or
            ExpressionType.IsTrue or
            ExpressionType.Negate or
            ExpressionType.NegateChecked or
            ExpressionType.Not or
            ExpressionType.OnesComplement or
            ExpressionType.PostDecrementAssign or
            ExpressionType.PostIncrementAssign or
            ExpressionType.PreDecrementAssign or
            ExpressionType.PreIncrementAssign or
            ExpressionType.Quote or
            ExpressionType.TypeAs or
            ExpressionType.UnaryPlus or
            ExpressionType.Unbox => Wrap(node, node.Graph),

            var unknown => throw new GraphEngineException($"Unknown unary expression type {unknown}"),
        };

        unary.ExpressionTypeNode = ExpressionTypeNode.Create(type, node.Graph);

        return unary;
    }
}
