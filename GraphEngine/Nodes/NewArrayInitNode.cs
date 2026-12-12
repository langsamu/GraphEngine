// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class NewArrayInitNode
{
    protected override NewArrayExpressionFactory FactoryMethod => Expression.NewArrayInit;
}
