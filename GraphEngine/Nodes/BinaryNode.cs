// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class BinaryNode
{
    public override Expression LinqExpression =>
        Expression.MakeBinary(
            ExpressionTypeNode.LinqExpressionType,
            Left.LinqExpression,
            Right.LinqExpression,
            LiftToNull ?? false,
            Method?.ReflectionMethod,
            Conversion?.LinqLambda);

    public static BinaryNode Create(GraphWrapperNode node, ExpressionType type)
    {
        ArgumentNullException.ThrowIfNull(node);

        var binary = (node, type) switch
        {
            (node: GraphWrapperNode n, type:
                ExpressionType.Add or
                ExpressionType.AddAssign or
                ExpressionType.AddAssignChecked or
                ExpressionType.AddChecked or
                ExpressionType.And or
                ExpressionType.AndAlso or
                ExpressionType.AndAssign or
                ExpressionType.ArrayIndex or
                ExpressionType.Assign or
                ExpressionType.Coalesce or
                ExpressionType.Divide or
                ExpressionType.DivideAssign or
                ExpressionType.Equal or
                ExpressionType.ExclusiveOr or
                ExpressionType.ExclusiveOrAssign or
                ExpressionType.GreaterThan or
                ExpressionType.GreaterThanOrEqual or
                ExpressionType.LeftShift or
                ExpressionType.LeftShiftAssign or
                ExpressionType.LessThan or
                ExpressionType.LessThanOrEqual or
                ExpressionType.Modulo or
                ExpressionType.ModuloAssign or
                ExpressionType.Multiply or
                ExpressionType.MultiplyAssign or
                ExpressionType.MultiplyAssignChecked or
                ExpressionType.MultiplyChecked or
                ExpressionType.NotEqual or
                ExpressionType.Or or
                ExpressionType.OrAssign or
                ExpressionType.OrElse or
                ExpressionType.Power or
                ExpressionType.PowerAssign or
                ExpressionType.RightShift or
                ExpressionType.RightShiftAssign or
                ExpressionType.Subtract or
                ExpressionType.SubtractAssign or
                ExpressionType.SubtractAssignChecked or
                ExpressionType.SubtractChecked) => Wrap(n, n.Graph),

            var unknown => throw new InvalidOperationException($"Unknown binary expression type {unknown}"),
        };

        binary.ExpressionTypeNode = ExpressionTypeNode.Create(type, node.Graph);

        return binary;
    }
}
