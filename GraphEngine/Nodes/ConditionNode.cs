// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ConditionNode
{
    public override Expression LinqExpression => Type switch
    {
        TypeNode type => Expression.Condition(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression, type.SystemType),
        _ => Expression.Condition(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression)
    };
}
