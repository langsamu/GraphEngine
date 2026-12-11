// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class ReferenceNotEqual(GraphWrapperNode node) : Binary(node, Vocabulary.ReferenceNotEqual)
{
    public override Linq.Expression LinqExpression => Linq.Expression.ReferenceNotEqual(Left.LinqExpression, Right.LinqExpression);
}
