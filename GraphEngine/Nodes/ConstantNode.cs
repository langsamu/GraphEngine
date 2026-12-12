// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ConstantNode
{
    public override Expression LinqExpression => Type switch
    {
        TypeNode type => Expression.Constant(Value, type.SystemType),
        _ => Expression.Constant(Value)
    };
}
