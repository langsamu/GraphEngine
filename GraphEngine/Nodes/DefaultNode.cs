// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class DefaultNode
{
    public override Expression LinqExpression => Expression.Default(Type.SystemType);
}
