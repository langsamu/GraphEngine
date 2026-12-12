// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ConstantNode
{
    public override Linq.Expression LinqExpression => Type switch
    {
        TypeNode type => Linq.Expression.Constant(Value, type.SystemType),
        _ => Linq.Expression.Constant(Value)
    };
}
