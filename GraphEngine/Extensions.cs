// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public static class Extensions
{
    public static GraphWrapperNode In(this INode node, IGraph graph) => new(node, graph);

    internal static IEnumerable<Expression> LinqExpressions(this IEnumerable<ExpressionNode> expressions) =>
        from e in expressions
        select e.LinqExpression;

    // See https://referencesource.microsoft.com/#System.Core/Microsoft/Scripting/Ast/BinaryExpression.cs,374
    internal static bool IsReferenceComparison(this BinaryExpression expression)
    {
        var left = expression.Left.Type;
        var right = expression.Right.Type;
        var method = expression.Method;
        var kind = expression.NodeType;

        return (kind == ExpressionType.Equal || kind == ExpressionType.NotEqual) &&
            method == null && !left.IsValueType && !right.IsValueType;
    }

    // See https://referencesource.microsoft.com/#System.Core/Microsoft/Scripting/Ast/TypeUtils.cs,d20b8274c8dc7b89
    internal static bool AreEquivalent(Type t1, Type t2) => t1 == t2 || t1.IsEquivalentTo(t2);
}
