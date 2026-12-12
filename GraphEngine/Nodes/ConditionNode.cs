// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ConditionNode
{
    public override Linq.Expression LinqExpression => Type switch
    {
        TypeNode type => Linq.Expression.Condition(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression, type.SystemType),
        _ => Linq.Expression.Condition(Test.LinqExpression, IfTrue.LinqExpression, IfFalse.LinqExpression)
    };
}
