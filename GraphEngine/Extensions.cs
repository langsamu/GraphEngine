// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public static class Extensions
{
    public static GraphWrapperNode In(this INode node, IGraph graph) => new(node, graph);

    internal static INode AsNode(this object value, IGraph graph) =>
        value switch
        {
            INode node => node,
            Uri uri => graph.CreateUriNode(uri),
            long number => graph.CreateLiteralNode(number.ToString(CultureInfo.InvariantCulture), UriFactory.Create(XmlSpecsHelper.XmlSchemaDataTypeInteger)),
            int number => graph.CreateLiteralNode(number.ToString(CultureInfo.InvariantCulture), UriFactory.Create(XmlSpecsHelper.XmlSchemaDataTypeInt)),
            Guid guid => graph.CreateUriNode(new Uri($"urn:uuid:{guid}")),
            bool bit => new BooleanNode(bit),
            _ => graph.CreateLiteralNode(Convert.ToString(value, CultureInfo.InvariantCulture)!)
        };

    internal static IEnumerable<Expression> LinqExpressions(this IEnumerable<ExpressionNode> expressions) =>
        from e in expressions
        select e.LinqExpression;

    internal static object AsObject(this GraphWrapperNode wrapper) => wrapper switch
    {
        IUriNode { NodeType: NodeType.Uri } uriNode => uriNode.Uri,
        ILiteralNode { NodeType: NodeType.Literal, DataType.AbsoluteUri: XmlSpecsHelper.XmlSchemaDataTypeString } literalNode => literalNode.Value,
        ILiteralNode { NodeType: NodeType.Literal, DataType.AbsoluteUri: XmlSpecsHelper.XmlSchemaDataTypeInteger } literalNode => long.Parse(literalNode.Value, CultureInfo.InvariantCulture),
        ILiteralNode { NodeType: NodeType.Literal, DataType.AbsoluteUri: XmlSpecsHelper.XmlSchemaDataTypeInt } literalNode => int.Parse(literalNode.Value, CultureInfo.InvariantCulture),
        _ => wrapper,
    };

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
