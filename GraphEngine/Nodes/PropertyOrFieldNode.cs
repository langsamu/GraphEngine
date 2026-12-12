// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class PropertyOrFieldNode
{
    public override Expression LinqExpression => ExpressionNode switch
    {
        not null => Expression.PropertyOrField(ExpressionNode.LinqExpression, Name),
        _ => throw new InvalidOperationException($"Expression missing from node {this}")
    };
}
