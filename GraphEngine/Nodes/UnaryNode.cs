// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class UnaryNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.MakeUnary(
        ExpressionType.LinqExpressionType,
        Operand.LinqExpression,
        Type?.SystemType!,
        Method?.ReflectionMethod);

    public static UnaryNode Create(GraphWrapperNode node, Linq.ExpressionType type)
    {
        ArgumentNullException.ThrowIfNull(node);

        var unary = type switch
        {
            Linq.ExpressionType.ArrayLength or
            Linq.ExpressionType.Convert or
            Linq.ExpressionType.ConvertChecked or
            Linq.ExpressionType.Decrement or
            Linq.ExpressionType.Increment or
            Linq.ExpressionType.IsFalse or
            Linq.ExpressionType.IsTrue or
            Linq.ExpressionType.Negate or
            Linq.ExpressionType.NegateChecked or
            Linq.ExpressionType.Not or
            Linq.ExpressionType.OnesComplement or
            Linq.ExpressionType.PostDecrementAssign or
            Linq.ExpressionType.PostIncrementAssign or
            Linq.ExpressionType.PreDecrementAssign or
            Linq.ExpressionType.PreIncrementAssign or
            Linq.ExpressionType.Quote or
            Linq.ExpressionType.TypeAs or
            Linq.ExpressionType.UnaryPlus or
            Linq.ExpressionType.Unbox => Wrap(node, node.Graph),

            _ => throw new GraphEngineException($"{type} is not unary"),
        };

        unary.ExpressionType = ExpressionTypeNode.Create(type, node.Graph);

        return unary;
    }
}
