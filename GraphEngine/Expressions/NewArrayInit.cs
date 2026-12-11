// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class NewArrayInit
{
    protected override NewArrayExpressionFactory FactoryMethod => Linq.Expression.NewArrayInit;
}
