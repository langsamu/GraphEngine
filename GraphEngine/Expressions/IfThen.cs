// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class IfThen(GraphWrapperNode node) : Condition(node, Vocabulary.IfThen)
{
    public override Linq.Expression LinqExpression => Linq.Expression.IfThen(Test.LinqExpression, IfTrue.LinqExpression);
}
